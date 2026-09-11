using UnityEngine;
using UnityEngine.InputSystem;

public class Interactor : MonoBehaviour
{
    [SerializeField] private Transform origin;
    [Space]
    [SerializeField] private float interactionRange = 3f;
    [SerializeField] private LayerMask interactableLayerMask;


    private InventoryContainer inventoryContainer;


    private void Start()
    {
        inventoryContainer = GetComponent<InventoryContainer>();
    }
    private void Update()
    {
    }

    public void InteractInput(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        Interact();
    }
    public void Interact()
    {
        TryInteract();
    }

    private void TryInteract()
    {
        Ray ray = new Ray(origin.position, origin.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, interactionRange))
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>();

            InteractionContext ctx = new InteractionContext(this, inventoryContainer);

            if (interactable != null && interactable.CanInteract(ctx))
            {
                interactable.OnInteract(ctx);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;

        if(origin == null)
        {

            Gizmos.DrawLine(transform.position, transform.position + transform.forward * interactionRange);
            return;
        }
        Gizmos.DrawLine(origin.position, origin.position + origin.forward * interactionRange);
    }
}
