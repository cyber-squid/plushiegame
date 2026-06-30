using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BookTopple : MonoBehaviour, IInteractable
{
    public GameObject toppledbooks;

    public void Interact()
    {
        toppledbooks.SetActive(true);
        this.gameObject.SetActive(false);
    }

}
