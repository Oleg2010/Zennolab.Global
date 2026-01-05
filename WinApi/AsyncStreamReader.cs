// Decompiled with JetBrains decompiler
// Type: Global.WinApi.AsyncStreamReader
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using System;
using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;

#nullable disable
namespace Global.WinApi;

internal class AsyncStreamReader : IDisposable
{
  internal const int DefaultBufferSize = 1024 /*0x0400*/;
  private const int MinBufferSize = 128 /*0x80*/;
  private Stream stream;
  private Encoding encoding;
  private Decoder decoder;
  private byte[] byteBuffer;
  private char[] charBuffer;
  private int _maxCharsPerBuffer;
  private Process process;
  private ProcessOutputCallBack userCallBack;
  private bool cancelOperation;
  private ManualResetEvent eofEvent;
  private Queue messageQueue;
  private StringBuilder sb;
  private bool bLastCarriageReturn;
  private int currentLinePos;

  internal AsyncStreamReader(
    Process process,
    Stream stream,
    ProcessOutputCallBack callback,
    Encoding encoding)
    : this(process, stream, callback, encoding, 1024 /*0x0400*/)
  {
  }

  internal AsyncStreamReader(
    Process process,
    Stream stream,
    ProcessOutputCallBack callback,
    Encoding encoding,
    int bufferSize)
  {
    this.Init(process, stream, callback, encoding, bufferSize);
    this.messageQueue = new Queue();
  }

  private void Init(
    Process process,
    Stream stream,
    ProcessOutputCallBack callback,
    Encoding encoding,
    int bufferSize)
  {
    this.process = process;
    this.stream = stream;
    this.encoding = encoding;
    this.userCallBack = callback;
    this.decoder = encoding.GetDecoder();
    if (bufferSize < 128 /*0x80*/)
      bufferSize = 128 /*0x80*/;
    this.byteBuffer = new byte[bufferSize];
    this._maxCharsPerBuffer = encoding.GetMaxCharCount(bufferSize);
    this.charBuffer = new char[this._maxCharsPerBuffer];
    this.cancelOperation = false;
    this.eofEvent = new ManualResetEvent(false);
    this.sb = (StringBuilder) null;
    this.bLastCarriageReturn = false;
  }

  public virtual void Close() => this.Dispose(true);

  void IDisposable.Dispose()
  {
    this.Dispose(true);
    GC.SuppressFinalize((object) this);
  }

  protected virtual void Dispose(bool disposing)
  {
    if (disposing && this.stream != null)
      this.stream.Close();
    if (this.stream != null)
    {
      this.stream = (Stream) null;
      this.encoding = (Encoding) null;
      this.decoder = (Decoder) null;
      this.byteBuffer = (byte[]) null;
      this.charBuffer = (char[]) null;
    }
    if (this.eofEvent == null)
      return;
    this.eofEvent.Close();
    this.eofEvent = (ManualResetEvent) null;
  }

  public virtual Encoding CurrentEncoding => this.encoding;

  public virtual Stream BaseStream => this.stream;

  internal void BeginReadLine()
  {
    if (this.cancelOperation)
      this.cancelOperation = false;
    if (this.sb == null)
    {
      this.sb = new StringBuilder(1024 /*0x0400*/);
      this.stream.BeginRead(this.byteBuffer, 0, this.byteBuffer.Length, new AsyncCallback(this.ReadBuffer), (object) null);
    }
    else
      this.FlushMessageQueue();
  }

  internal void CancelOperation() => this.cancelOperation = true;

  private void ReadBuffer(IAsyncResult ar)
  {
    int byteCount;
    try
    {
      byteCount = this.stream.EndRead(ar);
    }
    catch (IOException ex)
    {
      byteCount = 0;
    }
    catch (OperationCanceledException ex)
    {
      byteCount = 0;
    }
    if (byteCount == 0)
    {
      lock (this.messageQueue)
      {
        if (this.sb.Length != 0)
        {
          this.messageQueue.Enqueue((object) this.sb.ToString());
          this.sb.Length = 0;
        }
        this.messageQueue.Enqueue((object) null);
      }
      try
      {
        this.FlushMessageQueue();
      }
      finally
      {
        this.eofEvent?.Set();
      }
    }
    else
    {
      this.sb.Append(this.charBuffer, 0, this.decoder.GetChars(this.byteBuffer, 0, byteCount, this.charBuffer, 0));
      this.GetLinesFromStringBuilder();
      this.stream.BeginRead(this.byteBuffer, 0, this.byteBuffer.Length, new AsyncCallback(this.ReadBuffer), (object) null);
    }
  }

  private void GetLinesFromStringBuilder()
  {
    int index = this.currentLinePos;
    int num = 0;
    int length = this.sb.Length;
    if (this.bLastCarriageReturn && length > 0 && this.sb[0] == '\n')
    {
      index = 1;
      num = 1;
      this.bLastCarriageReturn = false;
    }
    for (; index < length; ++index)
    {
      char ch = this.sb[index];
      switch (ch)
      {
        case '\n':
        case '\r':
          string str = this.sb.ToString(num, index - num);
          num = index + 1;
          if (ch == '\r' && num < length && this.sb[num] == '\n')
          {
            ++num;
            ++index;
          }
          lock (this.messageQueue)
          {
            this.messageQueue.Enqueue((object) str);
            break;
          }
      }
    }
    if (length > 0 && this.sb[length - 1] == '\r')
      this.bLastCarriageReturn = true;
    if (num < length)
    {
      if (num == 0)
      {
        this.currentLinePos = index;
      }
      else
      {
        this.sb.Remove(0, num);
        this.currentLinePos = 0;
      }
    }
    else
    {
      this.sb.Length = 0;
      this.currentLinePos = 0;
    }
    this.FlushMessageQueue();
  }

  private void FlushMessageQueue()
  {
    while (this.messageQueue.Count > 0)
    {
      lock (this.messageQueue)
      {
        if (this.messageQueue.Count > 0)
        {
          string data = (string) this.messageQueue.Dequeue();
          if (!this.cancelOperation)
            this.userCallBack(data);
        }
      }
    }
  }

  internal void WaitUtilEOF()
  {
    if (this.eofEvent == null)
      return;
    this.eofEvent.WaitOne();
    this.eofEvent.Close();
    this.eofEvent = (ManualResetEvent) null;
  }
}
