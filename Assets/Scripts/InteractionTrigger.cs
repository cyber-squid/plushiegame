using UnityEngine;

public class InteractionTrigger : MonoBehaviour
{
    private PlayerInteraction playerInteraction;

    private void Awake()
    {
        playerInteraction = GetComponentInParent<PlayerInteraction>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        IInteractable interactable =
            other.GetComponent<IInteractable>();

        if (interactable != null)
        {
            playerInteraction.RegisterInteractable(interactable);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        IInteractable interactable =
            other.GetComponent<IInteractable>();

        if (interactable != null)
        {
            playerInteraction.UnregisterInteractable(interactable);
        }
    }
}