// Decompiled with JetBrains decompiler
// Type: Global.SpecialForms.AlertNotificator
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using DevExpress.XtraBars.Alerter;
using Global.Properties;
using Global.ZennoExtensions;
using NLog;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading;
using System.Windows.Forms;

#nullable disable
namespace Global.SpecialForms;

public class AlertNotificator
{
  private static readonly Lazy<AlertNotificator> _instance = new Lazy<AlertNotificator>((Func<AlertNotificator>) (() => new AlertNotificator()));
  private static readonly Logger _log = LogManager.GetCurrentClassLogger();
  private Color _backgroundColor;
  private Color _titleColor;
  private Color _messageColor;
  private double _opacity;
  private bool _isLargeAlerts;
  private AlertFormLocation _alertFormLocation;
  private readonly LimitedConcurrentQueue<AlertNotificator.AlertParams> _alertQueue = new LimitedConcurrentQueue<AlertNotificator.AlertParams>(50);

  public static AlertNotificator Instance => AlertNotificator._instance.Value;

  public Form ParentForm { get; set; }

  protected AlertNotificator()
  {
    this.ReinitAlertSettings();
    new Thread(new ThreadStart(this.ThreadFunc))
    {
      IsBackground = true,
      Name = nameof (AlertNotificator)
    }.Start();
  }

  private void ThreadFunc()
  {
    while (true)
    {
      int num = 0;
      int millisecondsTimeout = 1000;
      AlertNotificator.AlertParams result;
      while (this._alertQueue.TryDequeue(out result))
      {
        if (this.ParentForm != null && result != null && !GlobalSettings.Settings.ReadSetting<bool>("ZennoPoster", "Log", "MessageToLogOnly", (object) false))
        {
          while (!UIVariables.MainFormShown)
            Thread.Sleep(50);
          if (millisecondsTimeout < result.DelayInMilliSeconds)
            millisecondsTimeout = result.DelayInMilliSeconds;
          this.DisplayAlertInternal(result.AlertText, result.DelayInMilliSeconds, result.Caption, result.Image);
          ++num;
        }
        if (num > 20)
        {
          num = 0;
          Thread.Sleep(millisecondsTimeout);
          millisecondsTimeout = 1000;
        }
      }
      Thread.Sleep(500);
    }
  }

  public void ReinitAlertSettings()
  {
    string str = GlobalSettings.Settings.ReadSetting<string>("ProjectMaker", "ProjectPlayer", "AlertThemeName", (object) "Black");
    if (str == "Black")
    {
      this._backgroundColor = Color.Black;
      this._titleColor = Color.DarkGray;
      this._messageColor = Color.WhiteSmoke;
      this._opacity = 0.75;
    }
    if (str == "White")
    {
      this._backgroundColor = Color.White;
      this._titleColor = Color.DimGray;
      this._messageColor = Color.Black;
      this._opacity = 0.9;
    }
    if (str == "WhiteRed")
    {
      this._backgroundColor = Color.White;
      this._titleColor = Color.FromArgb(227, 111, 84);
      this._messageColor = Color.FromArgb(214, 33, 9);
      this._opacity = 0.9;
    }
    if (str == "Green")
    {
      this._backgroundColor = Color.FromArgb(39, 145, 10);
      this._titleColor = Color.FromArgb(245, 245, 250);
      this._messageColor = Color.White;
      this._opacity = 0.9;
    }
    if (str == "Orange")
    {
      this._backgroundColor = Color.FromArgb(245, 83, 29);
      this._titleColor = Color.FromArgb(250, 250, 250);
      this._messageColor = Color.White;
      this._opacity = 0.9;
    }
    if (str == "Blue")
    {
      this._backgroundColor = Color.FromArgb(14, 117, 207);
      this._titleColor = Color.FromArgb(250, 250, 250);
      this._messageColor = Color.White;
      this._opacity = 0.9;
    }
    switch (GlobalSettings.Settings.ReadSetting<string>("ProjectMaker", "ProjectPlayer", "AlertLocation", (object) "BottomRight"))
    {
      case "BottomLeft":
        this._alertFormLocation = AlertFormLocation.BottomLeft;
        break;
      case "TopLeft":
        this._alertFormLocation = AlertFormLocation.TopLeft;
        break;
      case "TopRight":
        this._alertFormLocation = AlertFormLocation.TopRight;
        break;
      default:
        this._alertFormLocation = AlertFormLocation.BottomRight;
        break;
    }
    this._isLargeAlerts = GlobalSettings.Settings.ReadSetting<bool>("ProjectMaker", "ProjectPlayer", "LargeAlerts", (object) false);
  }

  public void DisplayAlert(
    string caption = null,
    string alertText = "",
    Bitmap image = null,
    int delayInMilliSeconds = 3000)
  {
    if (caption == null)
      caption = ZennoLab_GlobalStringResources.оповещение;
    this._alertQueue.Enqueue(new AlertNotificator.AlertParams()
    {
      AlertText = alertText,
      Caption = caption,
      DelayInMilliSeconds = delayInMilliSeconds,
      Image = image
    });
  }

  public void DisplayQuestion(
    string caption = null,
    string alertText = "",
    Bitmap image = null,
    int delayInMilliSeconds = 3000,
    AlertButtonClickEventHandler buttonClick = null)
  {
    if (caption == null)
      caption = ZennoLab_GlobalStringResources.вопрос;
    if (this.ParentForm == null)
      return;
    this.DisplayQuestionInternal(alertText, delayInMilliSeconds, caption, image, buttonClick);
  }

  private void DisplayAlertInternal(
    string alertText,
    int delayInMilliSeconds,
    string caption,
    Bitmap image = null)
  {
    if (Variables.IsTestSystem)
      return;
    try
    {
      UIVariables.MainContext.Post((SendOrPostCallback) (obj =>
      {
        try
        {
          AlertControl alertControl = new AlertControl();
          alertControl.AutoFormDelay = delayInMilliSeconds;
          alertControl.ShowCloseButton = true;
          alertControl.ShowPinButton = false;
          alertControl.FormDisplaySpeed = AlertFormDisplaySpeed.Fast;
          alertControl.FormShowingEffect = !UIVariables.IsRDPOrVNC ? AlertFormShowingEffect.FadeIn : AlertFormShowingEffect.MoveVertical;
          alertControl.AutoHeight = !this._isLargeAlerts;
          alertControl.FormLocation = this._alertFormLocation;
          alertControl.LookAndFeel.UseDefaultLookAndFeel = false;
          alertControl.LookAndFeel.SetUltraFlatStyle();
          alertControl.AllowHotTrack = false;
          alertControl.BeforeFormShow += (AlertFormEventHandler) ((o, e) =>
          {
            e.AlertForm.OpacityLevel = this._opacity;
            e.AlertForm.Paint += new PaintEventHandler(this.AlertFormPaint);
            e.AlertForm.Click += (EventHandler) ((o1, e1) => e.AlertForm.Close());
            e.AlertForm.TransparencyKey = Color.Aqua;
          });
          alertControl.Show(this.ParentForm, caption, alertText, (Image) image);
        }
        catch (Exception ex)
        {
          AlertNotificator._log.Debug(ex, "Failed to create alert");
        }
      }), (object) null);
    }
    catch (Exception ex)
    {
      AlertNotificator._log.Debug(ex, "Failed to invoke alert");
    }
  }

  private void DisplayQuestionInternal(
    string alertText,
    int delayInMilliSeconds,
    string caption,
    Bitmap image,
    AlertButtonClickEventHandler buttonClick)
  {
    if (Variables.IsTestSystem)
      return;
    try
    {
      this.ParentForm.InvokeSelf((Action) (() =>
      {
        try
        {
          AlertControl alertControl = new AlertControl()
          {
            AutoFormDelay = delayInMilliSeconds,
            ShowCloseButton = true,
            ShowPinButton = false,
            AutoHeight = false,
            FormDisplaySpeed = AlertFormDisplaySpeed.Fast,
            FormShowingEffect = !UIVariables.IsRDPOrVNC ? AlertFormShowingEffect.FadeIn : AlertFormShowingEffect.MoveVertical,
            FormLocation = this._alertFormLocation
          };
          alertControl.LookAndFeel.UseDefaultLookAndFeel = false;
          alertControl.LookAndFeel.SetUltraFlatStyle();
          alertControl.AllowHotTrack = false;
          alertControl.BeforeFormShow += (AlertFormEventHandler) ((o, e) =>
          {
            e.AlertForm.OpacityLevel = this._opacity;
            e.AlertForm.Paint += new PaintEventHandler(this.AlertFormPaint);
            e.AlertForm.TransparencyKey = Color.Aqua;
          });
          AlertButton alertButton1 = new AlertButton()
          {
            Name = "OK",
            Image = (Image) Resources.ok
          };
          AlertButton alertButton2 = new AlertButton()
          {
            Name = "Cancel",
            Image = (Image) Resources.cancel
          };
          alertControl.Buttons.Add((object) alertButton1);
          alertControl.Buttons.Add((object) alertButton2);
          if (buttonClick != null)
            alertControl.ButtonClick += buttonClick;
          alertControl.Show(new Form(), caption, alertText, (Image) image);
        }
        catch (Exception ex)
        {
          AlertNotificator._log.Debug(ex, "Failed to create alert question");
        }
      }));
    }
    catch (Exception ex)
    {
      AlertNotificator._log.Debug(ex, "Failed to invoke alert question");
    }
  }

  private void AlertFormPaint(object sender, PaintEventArgs e)
  {
    if (!(sender is AlertForm alertForm))
      return;
    using (SolidBrush solidBrush = new SolidBrush(Color.Aqua))
      e.Graphics.FillRectangle((Brush) solidBrush, e.ClipRectangle);
    using (SolidBrush solidBrush1 = new SolidBrush(this._backgroundColor))
    {
      Graphics graphics = e.Graphics;
      SolidBrush solidBrush2 = solidBrush1;
      int x = e.ClipRectangle.Location.X;
      Rectangle clipRectangle = e.ClipRectangle;
      int y = clipRectangle.Y;
      clipRectangle = e.ClipRectangle;
      int width = clipRectangle.Width;
      clipRectangle = e.ClipRectangle;
      int height = clipRectangle.Height - 1;
      Rectangle rect = new Rectangle(x, y, width, height);
      graphics.FillRectangle((Brush) solidBrush2, rect);
    }
    Rectangle clipRectangle1 = e.ClipRectangle;
    Rectangle layoutRectangle1 = new Rectangle()
    {
      X = 60,
      Y = 5
    };
    layoutRectangle1.Width = clipRectangle1.Width - layoutRectangle1.X - 10;
    layoutRectangle1.Height = 14;
    using (Font font = new Font("Tahoma", 10f))
    {
      using (SolidBrush solidBrush = new SolidBrush(this._titleColor))
        e.Graphics.DrawString(alertForm.AlertInfo.Caption, font, (Brush) solidBrush, (RectangleF) layoutRectangle1);
    }
    Rectangle layoutRectangle2 = new Rectangle()
    {
      X = 60,
      Y = layoutRectangle1.Bottom + 9,
      Width = clipRectangle1.Width - layoutRectangle1.X - 10
    };
    layoutRectangle2.Height = clipRectangle1.Height - layoutRectangle2.Y - 9;
    using (Font font = new Font("Tahoma", 8f))
    {
      using (SolidBrush solidBrush = new SolidBrush(this._messageColor))
        e.Graphics.DrawString(alertForm.AlertInfo.Text, font, (Brush) solidBrush, (RectangleF) layoutRectangle2);
    }
    if (alertForm.AlertInfo.Image == null)
      return;
    Rectangle rect1 = new Rectangle()
    {
      X = 30 - alertForm.AlertInfo.Image.Width / 2,
      Y = clipRectangle1.Height / 2 - alertForm.AlertInfo.Image.Height / 2,
      Width = alertForm.AlertInfo.Image.Width,
      Height = alertForm.AlertInfo.Image.Height
    };
    e.Graphics.DrawImage(alertForm.AlertInfo.Image, rect1);
  }

  protected static void DrawRoundedRectangle(
    Graphics gfx,
    Rectangle bounds,
    int cornerRadius,
    Pen drawPen,
    Brush brush)
  {
    GraphicsPath path = new GraphicsPath();
    drawPen.EndCap = drawPen.StartCap = LineCap.Round;
    path.AddArc(bounds.X, bounds.Y, cornerRadius, cornerRadius, 180f, 90f);
    path.AddArc(bounds.X + bounds.Width - cornerRadius, bounds.Y, cornerRadius, cornerRadius, 270f, 90f);
    path.AddArc(bounds.X + bounds.Width - cornerRadius, bounds.Y + bounds.Height - cornerRadius, cornerRadius, cornerRadius, 0.0f, 90f);
    path.AddArc(bounds.X, bounds.Y + bounds.Height - cornerRadius, cornerRadius, cornerRadius, 90f, 90f);
    path.CloseAllFigures();
    gfx.FillPath(brush, path);
    gfx.DrawPath(drawPen, path);
  }

  private class AlertParams
  {
    public string AlertText { get; set; }

    public int DelayInMilliSeconds { get; set; }

    public string Caption { get; set; }

    public Bitmap Image { get; set; }
  }
}
