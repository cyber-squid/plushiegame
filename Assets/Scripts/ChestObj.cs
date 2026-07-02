using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChestObj : MonoBehaviour, IInteractable
{


    public Sprite openChest;
    public SpriteRenderer spriteRenderer;
    bool canOpen;

    public void Interact()
    {
        Debug.Log("hello");
        if (GameManager.Instance.HasFlag(GameFlag.GotChestKey))
        {
            if (!GameManager.Instance.HasFlag(GameFlag.OpenedChest))
            {
                spriteRenderer.sprite = openChest;
                GameManager.Instance.SetFlag(GameFlag.OpenedChest);
                DialogueManager.Instance.StartDialogue(new List<string> {
                "You opened the chest to find a picture of a tea party, with Toothy in the middle."});
            }
            else return;
        }
        else
        {
            DialogueManager.Instance.StartDialogue(new List<string> {
                "BUNNY: It's the chest! But my arms are too short to reach the key on the rack..."});


        }
    }

    IEnumerator Wait()
    {
        canOpen = false;
        yield return new WaitForSeconds(0.3f);
        canOpen = true;
    }
}
