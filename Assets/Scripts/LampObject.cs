using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LampObject : MonoBehaviour, IInteractable
{
    public GameObject drawer;
    public Sprite drawersprite;
    public GameObject newcollectible;
    public GameObject darknessovercam;

    public void Interact()
    {
        GameManager.Instance.SetFlag(GameFlag.ActivatedLamp);
        drawer.GetComponent<SpriteRenderer>().sprite = drawersprite;
        newcollectible.SetActive(true);
        darknessovercam.SetActive(false);
        //DialogueManager.Instance.StartDialogue(new System.Collections.Generic.List<string> { "Put the {OBJECT} in the lamp.", "It looks like " });

    }
}
