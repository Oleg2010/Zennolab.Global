// Decompiled with JetBrains decompiler
// Type: Global.Helpers.ProcessCollection
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using NLog;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

#nullable disable
namespace Global.Helpers;

public class ProcessCollection
{
  private readonly ConcurrentBag<ProcessCollection.ProcessNode> _processes = new ConcurrentBag<ProcessCollection.ProcessNode>();
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();

  public static IEnumerable<string> ExcludeNames { get; internal set; }

  public static IEnumerable<string> KnownNames { get; internal set; }

  public bool UseOnlyRootProcess { get; set; }

  public ProcessCollection(IEnumerable<string> knownNames, IEnumerable<string> excludeNames)
  {
    Process currentProcess = Process.GetCurrentProcess();
    this._processes.Add(new ProcessCollection.ProcessNode(currentProcess.Id, currentProcess.ProcessName));
    ProcessCollection.ProcessNode.OwnPid = currentProcess.Id;
    ProcessCollection.KnownNames = ProcessCollection.ProcessNode.KnownNames = (knownNames != null ? (IEnumerable<string>) knownNames.Select<string, string>((Func<string, string>) (n => n.ToLowerInvariant())).ToArray<string>() : (IEnumerable<string>) (string[]) null) ?? Enumerable.Empty<string>();
    ProcessCollection.ExcludeNames = ProcessCollection.ProcessNode.ExcludeNames = (excludeNames != null ? (IEnumerable<string>) excludeNames.Select<string, string>((Func<string, string>) (n => n.ToLowerInvariant())).ToArray<string>() : (IEnumerable<string>) (string[]) null) ?? Enumerable.Empty<string>();
  }

  public ProcessCollection(
    int parentId,
    IEnumerable<string> knownNames,
    IEnumerable<string> excludeNames)
  {
    Process processById = Process.GetProcessById(parentId);
    this._processes.Add(new ProcessCollection.ProcessNode(processById.Id, processById.ProcessName));
    ProcessCollection.ProcessNode.OwnPid = processById.Id;
    ProcessCollection.KnownNames = ProcessCollection.ProcessNode.KnownNames = (knownNames != null ? (IEnumerable<string>) knownNames.Select<string, string>((Func<string, string>) (n => n.ToLowerInvariant())).ToArray<string>() : (IEnumerable<string>) (string[]) null) ?? Enumerable.Empty<string>();
    ProcessCollection.ExcludeNames = ProcessCollection.ProcessNode.ExcludeNames = (excludeNames != null ? (IEnumerable<string>) excludeNames.Select<string, string>((Func<string, string>) (n => n.ToLowerInvariant())).ToArray<string>() : (IEnumerable<string>) (string[]) null) ?? Enumerable.Empty<string>();
  }

  public (int, bool) Add(int id, int parentId, string name)
  {
    IEnumerable<string> excludeNames = ProcessCollection.ExcludeNames;
    if ((excludeNames != null ? (excludeNames.Contains<string>(name.ToLowerInvariant()) ? 1 : 0) : 0) != 0)
      return (-1, false);
    IEnumerable<string> knownNames1 = ProcessCollection.KnownNames;
    bool flag = knownNames1 != null && knownNames1.Contains<string>(name.ToLowerInvariant());
    foreach (ProcessCollection.ProcessNode process in this._processes)
    {
      int num = process.Add(id, parentId, name);
      if (num >= 0)
        return (num, flag);
    }
    if (this.UseOnlyRootProcess)
      return (-1, flag);
    IEnumerable<string> knownNames2 = ProcessCollection.KnownNames;
    if ((knownNames2 != null ? (knownNames2.Contains<string>(name.ToLowerInvariant()) ? 1 : 0) : 0) == 0)
      return (-1, false);
    this._processes.Add(new ProcessCollection.ProcessNode(id, name));
    return (id, flag);
  }

  public int Remove(int id)
  {
    foreach (ProcessCollection.ProcessNode process in this._processes)
    {
      int num = process.Remove(id);
      if (num >= 0)
        return num;
    }
    return -1;
  }

  public bool Contains(int id)
  {
    foreach (ProcessCollection.ProcessNode process in this._processes)
    {
      if (process.GetProcess(id) != null)
        return true;
    }
    return false;
  }

  public List<int> GetChildrenIds(int id)
  {
    foreach (ProcessCollection.ProcessNode process1 in this._processes)
    {
      ProcessCollection.ProcessNode process2 = process1.GetProcess(id);
      if (process2 != null)
        return process2.GetChildrenIds();
    }
    return (List<int>) null;
  }

  public bool SetMemoryUsage(int id, long workingSet, long commit)
  {
    foreach (ProcessCollection.ProcessNode process in this._processes)
    {
      if (process.SetMemoryUsage(id, workingSet, commit))
        return true;
    }
    return false;
  }

  public void GetMemoryUsage(out long workingSet, out long commit)
  {
    workingSet = commit = 0L;
    foreach (ProcessCollection.ProcessNode process in this._processes)
    {
      long workingSet1;
      long commit1;
      process.GetMemoryUsage(out workingSet1, out commit1);
      workingSet += workingSet1;
      commit += commit1;
    }
  }

  public (long, long) GetProcessTreeMemoryUsage(int processId)
  {
    ProcessCollection.ProcessNode processNode = (ProcessCollection.ProcessNode) null;
    foreach (ProcessCollection.ProcessNode process in this._processes)
    {
      processNode = process.GetProcess(processId);
      if (processNode != null)
        break;
    }
    if (processNode == null)
      return (0L, 0L);
    long workingSet;
    long commit;
    processNode.GetMemoryUsage(out workingSet, out commit);
    return (workingSet, commit);
  }

  public sealed class ProcessNode
  {
    private readonly object _syncObj = new object();

    public static IEnumerable<string> ExcludeNames { get; internal set; }

    public static IEnumerable<string> KnownNames { get; internal set; }

    public static int OwnPid { get; set; }

    public int Pid { get; }

    public string Name { get; }

    public bool IsKnownName { get; }

    public long WorkingSet { get; private set; }

    public long Commit { get; private set; }

    private HashSet<ProcessCollection.ProcessNode> ChildProcesses { get; set; }

    public ProcessNode(int pid, string name)
    {
      this.Pid = pid;
      this.Name = name;
      IEnumerable<string> knownNames = ProcessCollection.ProcessNode.KnownNames;
      this.IsKnownName = knownNames != null && knownNames.Contains<string>(name.ToLowerInvariant());
    }

    public int Add(int id, int parentId, string name)
    {
      try
      {
        IEnumerable<string> excludeNames = ProcessCollection.ProcessNode.ExcludeNames;
        if ((excludeNames != null ? (excludeNames.Contains<string>(name.ToLowerInvariant()) ? 1 : 0) : 0) != 0)
          return -1;
        ProcessCollection.ProcessNode process = this.GetProcess(parentId);
        IEnumerable<string> knownNames = ProcessCollection.ProcessNode.KnownNames;
        bool flag = knownNames != null && knownNames.Contains<string>(name.ToLowerInvariant());
        if (process > null | flag)
        {
          ProcessCollection.ProcessNode createdNode;
          ProcessCollection.ProcessNode processNode = this.AddInternal(id, parentId, name, out createdNode);
          if (createdNode != null && createdNode.IsKnownName)
            return createdNode.Pid;
          if (processNode != null)
          {
            if (processNode.IsKnownName)
              return processNode.Pid;
          }
        }
      }
      catch (Exception ex)
      {
        ProcessCollection._log.Debug(ex, "Error in ProcessCollection.ProcessNode.Add");
      }
      return -1;
    }

    private ProcessCollection.ProcessNode AddInternal(
      int id,
      int parentId,
      string name,
      out ProcessCollection.ProcessNode createdNode)
    {
      createdNode = (ProcessCollection.ProcessNode) null;
      lock (this._syncObj)
      {
        if (this.Pid == parentId)
        {
          if (this.ChildProcesses == null)
            this.ChildProcesses = new HashSet<ProcessCollection.ProcessNode>();
          this.ChildProcesses.Add(createdNode = new ProcessCollection.ProcessNode(id, name));
          return this;
        }
        if (this.ChildProcesses != null)
        {
          foreach (ProcessCollection.ProcessNode childProcess in this.ChildProcesses)
          {
            ProcessCollection.ProcessNode processNode = childProcess.AddInternal(id, parentId, name, out createdNode);
            if (processNode != null)
              return this.IsKnownName ? this : processNode;
          }
        }
        return (ProcessCollection.ProcessNode) null;
      }
    }

    public int Remove(int id)
    {
      try
      {
        ProcessCollection.ProcessNode removedNode;
        ProcessCollection.ProcessNode processNode = this.RemoveInternal(id, out removedNode);
        if (removedNode != null && removedNode.IsKnownName)
          return removedNode.Pid;
        if (processNode != null)
        {
          if (processNode.IsKnownName)
            return processNode.Pid;
        }
      }
      catch (Exception ex)
      {
        ProcessCollection._log.Debug(ex, "Error in ProcessCollection.ProcessNode.Remove");
      }
      return -1;
    }

    private ProcessCollection.ProcessNode RemoveInternal(
      int id,
      out ProcessCollection.ProcessNode removedNode)
    {
      removedNode = (ProcessCollection.ProcessNode) null;
      lock (this._syncObj)
      {
        if (this.ChildProcesses != null)
        {
          removedNode = this.ChildProcesses.FirstOrDefault<ProcessCollection.ProcessNode>((Func<ProcessCollection.ProcessNode, bool>) (p => p.Pid == id));
          if (removedNode != null)
          {
            this.ChildProcesses.Remove(removedNode);
            return this;
          }
          foreach (ProcessCollection.ProcessNode childProcess in this.ChildProcesses)
          {
            ProcessCollection.ProcessNode processNode = childProcess.RemoveInternal(id, out removedNode);
            if (processNode != null)
              return this.IsKnownName ? this : processNode;
          }
        }
        return (ProcessCollection.ProcessNode) null;
      }
    }

    public ProcessCollection.ProcessNode GetProcess(int id)
    {
      try
      {
        return this.GetProcessInternal(id);
      }
      catch (Exception ex)
      {
        ProcessCollection._log.Debug(ex, "Error in ProcessCollection.ProcessNode.GetProcess");
      }
      return (ProcessCollection.ProcessNode) null;
    }

    private ProcessCollection.ProcessNode GetProcessInternal(int id)
    {
      if (this.Pid == id)
        return this;
      lock (this._syncObj)
      {
        if (this.ChildProcesses != null)
        {
          ProcessCollection.ProcessNode processInternal1 = this.ChildProcesses.FirstOrDefault<ProcessCollection.ProcessNode>((Func<ProcessCollection.ProcessNode, bool>) (p => p.Pid == id));
          if (processInternal1 != null)
            return processInternal1;
          foreach (ProcessCollection.ProcessNode childProcess in this.ChildProcesses)
          {
            ProcessCollection.ProcessNode processInternal2 = childProcess.GetProcessInternal(id);
            if (processInternal2 != null)
              return processInternal2;
          }
        }
        return (ProcessCollection.ProcessNode) null;
      }
    }

    public List<int> GetChildrenIds()
    {
      try
      {
        return this.GetChildrenIdsInternal();
      }
      catch (Exception ex)
      {
        ProcessCollection._log.Debug(ex, "Error in ProcessCollection.ProcessNode.GetChildrenIds");
      }
      return (List<int>) null;
    }

    private List<int> GetChildrenIdsInternal()
    {
      lock (this._syncObj)
      {
        if (this.ChildProcesses == null)
          return (List<int>) null;
        List<int> list = this.ChildProcesses.Select<ProcessCollection.ProcessNode, int>((Func<ProcessCollection.ProcessNode, int>) (p => p.Pid)).ToList<int>();
        foreach (ProcessCollection.ProcessNode childProcess in this.ChildProcesses)
        {
          List<int> childrenIdsInternal = childProcess.GetChildrenIdsInternal();
          if (childrenIdsInternal != null)
            list.AddRange((IEnumerable<int>) childrenIdsInternal);
        }
        return list;
      }
    }

    public bool SetMemoryUsage(int id, long workingSet, long commit)
    {
      try
      {
        ProcessCollection.ProcessNode process = this.GetProcess(id);
        if (process != null)
        {
          process.WorkingSet = workingSet;
          process.Commit = commit;
          return true;
        }
      }
      catch (Exception ex)
      {
        ProcessCollection._log.Debug(ex, "Error in ProcessCollection.ProcessNode.SetMemoryUsage");
      }
      return false;
    }

    public void GetMemoryUsage(out long workingSet, out long commit)
    {
      this.GetMemoryUsageInternal(out workingSet, out commit);
    }

    public void GetMemoryUsageInternal(out long workingSet, out long commit)
    {
      workingSet = commit = 0L;
      try
      {
        lock (this._syncObj)
        {
          workingSet = this.WorkingSet;
          commit = this.Commit;
          if (this.ChildProcesses == null)
            return;
          foreach (ProcessCollection.ProcessNode childProcess in this.ChildProcesses)
          {
            long workingSet1;
            long commit1;
            childProcess.GetMemoryUsageInternal(out workingSet1, out commit1);
            workingSet += workingSet1;
            commit += commit1;
          }
        }
      }
      catch (Exception ex)
      {
        ProcessCollection._log.Debug(ex, "Error in ProcessCollection.ProcessNode.GetMemoryUsage");
      }
    }

    public override int GetHashCode() => this.Pid;

    public override bool Equals(object obj)
    {
      return obj is ProcessCollection.ProcessNode && this.Pid == ((ProcessCollection.ProcessNode) obj).Pid;
    }
  }
}
