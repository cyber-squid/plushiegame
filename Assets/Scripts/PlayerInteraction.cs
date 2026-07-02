using System.Collections.Generic;
using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    // Everything currently nearby
    private List<IInteractable> nearbyObjects = new List<IInteractable>();

    void Update()
    {
        if (Input.GetKeyDown(interactKey) && !DialogueManager.Instance.IsDialogueActive)
        {
            TryInteract();
        }
    }

    void TryInteract()
    {
        IInteractable closest = GetClosestInteractable();

        if (closest != null)
        {
            closest.Interact();
        }
    }

    IInteractable GetClosestInteractable()
    {
        float closestDistance = Mathf.Infinity;
        IInteractable closest = null;

        foreach (IInteractable interactable in nearbyObjects)
        {
            MonoBehaviour interactableMono = interactable as MonoBehaviour;

            if (interactableMono == null)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                interactableMono.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = interactable;
            }
        }

        return closest;
    }

    public void RegisterInteractable(IInteractable interactable)
    {
        if (!nearbyObjects.Contains(interactable))
        {
            nearbyObjects.Add(interactable);
        }
    }

    public void UnregisterInteractable(IInteractable interactable)
    {
        if (nearbyObjects.Contains(interactable))
        {
            nearbyObjects.Remove(interactable);
        }
    }
}