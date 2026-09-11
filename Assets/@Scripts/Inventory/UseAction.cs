using UnityEngine;


public abstract class UseAction : ScriptableObject
{
    public abstract bool CanUse(UseActionContext ctx);
    public abstract void Use(UseActionContext ctx);
}
