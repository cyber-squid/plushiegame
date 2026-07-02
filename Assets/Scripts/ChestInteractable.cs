using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChestInteractable : MonoBehaviour, IInteractable
{
    public Sprite openChest;
    SpriteRenderer spriteRenderer;

    public void Interact()
    {
        if (GameManager.Instance.HasFlag(GameFlag.GotChestKey))
        {
            if (!GameManager.Instance.HasFlag(GameFlag.OpenedChest))
            {
                spriteRenderer.sprite = openChest;
                GameManager.Instance.SetFlag(GameFlag.OpenedChest);


                DialogueManager.Instance.StartDialogue(new List<string> {
                "You opened the chest to find a picture of a tea party, with Toothy in the middle." ,
                "BUNNY: Now to get back down!"});
            }
            else return;
        }
        else 
        {
            DialogueManager.Instance.StartDialogue(new List<string> {
                "BUNNY: The memory box! There should be proof that Toothy was a part of the parties inside." ,
                "BUNNY: But my arms aren't long enough to reach the key..."});
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

}
