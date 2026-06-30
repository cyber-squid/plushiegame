using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class DrawerInteract : MonoBehaviour, IInteractable
{

    public bool isDragging = false;
    public bool shouldDragBottomShelf = true; 

    [SerializeField] GameObject shelf;
    [SerializeField] PlayerController controller;

    public void Interact()
    {
        isDragging = !isDragging;
    }


    void FixedUpdate()
    {
        if (!isDragging) return;

        if (shouldDragBottomShelf)
        {
            if (controller.input.x < 0)
            {
                shelf.transform.localPosition += new Vector3(-0.02f, 0, 0);
                if (shelf.transform.localPosition.x < -1.4f)
                {
                    shelf.transform.localPosition = new Vector3(-1.4f, 0, 0);
                    isDragging = false;
                    shouldDragBottomShelf = false;
                }
            }
        }

    }

}
