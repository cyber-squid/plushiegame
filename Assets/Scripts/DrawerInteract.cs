using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class DrawerInteract : MonoBehaviour, IInteractable
{

    public bool isDragging = false;
    public bool shouldDragShelf = true; 

    [SerializeField] GameObject shelf;
    [SerializeField] PlayerController controller;

    public float moveAmount = -0.02f;
    public float maxMoveAmount = -1f;

    [SerializeField] GameObject shelftoactivate;
    public void Interact()
    {
        isDragging = !isDragging;
    }


    void FixedUpdate()
    {
        if (!isDragging) return;

        if (shouldDragShelf)
        {
            controller.lockVerticalMovement = true;

            if (controller.input.x < 0)
            {
                shelf.transform.localPosition += new Vector3(moveAmount, 0, 0);
                if (shelf.transform.localPosition.x < maxMoveAmount)
                {
                    shelf.transform.localPosition = new Vector3(maxMoveAmount, 0, 0);
                    controller.lockVerticalMovement = false;
                    isDragging = false;
                    shouldDragShelf = false;

                    GetComponent<BoxCollider2D>().enabled = false;
                    if (shelftoactivate) shelftoactivate.SetActive(true);
                    this.enabled = false;
                }
            }
        }

    }

}
