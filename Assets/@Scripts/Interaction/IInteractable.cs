public interface IInteractable
{
    public bool CanInteract(InteractionContext ctx);

    public void OnInteract(InteractionContext ctx);
}
