using UnityEngine;

public class Interactable : MonoBehaviour, IInteractable
{
    public virtual bool CanInteract(InteractionContext ctx)
    {
        return true;
    }
    public virtual void OnInteract(InteractionContext ctx)
    {
        Debug.Log("Interacted with " + gameObject.name);
    }
}
