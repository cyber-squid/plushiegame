using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyCollectible : MonoBehaviour, IInteractable
{

    public GameObject key;
    public GameObject cane;

    public void Interact()
    {
        Debug.Log("hiya");

        if (GameManager.Instance.HasFlag(GameFlag.GotCane)) 
        {
            GameManager.Instance.SetFlag(GameFlag.GotChestKey);

            DialogueManager.Instance.StartDialogue(new List<string> {
                "You reached the key with the cane!"});
            cane.SetActive(true);
            key.gameObject.SetActive(false);
        }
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
