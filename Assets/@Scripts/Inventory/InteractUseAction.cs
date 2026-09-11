
using UnityEngine;

[CreateAssetMenu(fileName = "new InteractUseAction", menuName = "Use Actions/Interact")]
public class InteractUseAction : UseAction
{
    public override bool CanUse(UseActionContext ctx)
    {
        return ctx.interactor != null;
    }
    public override void Use(UseActionContext ctx)
    {
        if (ctx.interactor != null)
        {
            ctx.interactor.Interact();
        }
    }
}
