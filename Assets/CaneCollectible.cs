using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CaneCollectible : MonoBehaviour, IInteractable
{
    public void Interact()
    {
        GameManager.Instance.SetFlag(GameFlag.GotCane);

        DialogueManager.Instance.StartDialogue(new List<string> {
                "You picked up the toy cane."});
        this.gameObject.SetActive(false);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
