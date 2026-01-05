// Decompiled with JetBrains decompiler
// Type: Global.SpecialForms.ZennoMessageBoxAccessible
// Assembly: Global, Version=9.9.1.1359, Culture=neutral, PublicKeyToken=null
// MVID: 141F87B8-D258-48FA-B667-C9C8AD4501D2
// Assembly location: D:\ZennoLab\RU\ZennoPoster Pro V7\7.8.9.0\Progs\Global.dll

using DevExpress.Accessibility;
using System.Drawing;
using System.Windows.Forms;

#nullable disable
namespace Global.SpecialForms;

public class ZennoMessageBoxAccessible(ZennoMessageBoxForm form) : ContainerBaseAccessible((System.Windows.Forms.Control) form)
{
  public ZennoMessageBoxForm Control => base.Control as ZennoMessageBoxForm;

  public override AccessibleObject Parent => this.Control.GetParentAccessible();

  protected override ChildrenInfo GetChildrenInfo()
  {
    ChildrenInfo childrenInfo = base.GetChildrenInfo();
    if (this.Control.Message.Icon != null)
      childrenInfo[(object) "Icon"] = 1;
    childrenInfo[(object) ChildType.Text] = 1;
    return childrenInfo;
  }

  protected override AccessibleRole GetRole() => AccessibleRole.Dialog;

  protected override string GetName() => this.Control.Message.Caption;

  protected override void OnChildrenCountChanged()
  {
    if (this.Control.Message.Icon != null)
      this.AddChild((BaseAccessible) new ZennoMessageBoxAccessible.ZennoMessageIconAccessible(this.Control));
    this.AddChild((BaseAccessible) new ZennoMessageBoxAccessible.ZennoMessageLabelAccessible(this.Control));
    base.OnChildrenCountChanged();
  }

  protected class ZennoMessageLabelAccessible : BaseAccessible
  {
    private readonly ZennoMessageBoxForm _form;

    public override Rectangle ClientBounds => this._form.MessageRectangle;

    public ZennoMessageLabelAccessible(ZennoMessageBoxForm form) => this._form = form;

    protected override AccessibleRole GetRole() => AccessibleRole.StaticText;

    protected override string GetName() => this._form.Message.Text;
  }

  protected class ZennoMessageIconAccessible : BaseAccessible
  {
    private readonly ZennoMessageBoxForm _form;

    public override Rectangle ClientBounds => this._form.IconRectangle;

    public ZennoMessageIconAccessible(ZennoMessageBoxForm form) => this._form = form;

    protected override AccessibleRole GetRole() => AccessibleRole.Graphic;
  }
}
