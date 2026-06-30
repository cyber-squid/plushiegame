using UnityEngine;

public class HornCollectible : MonoBehaviour, IInteractable
{
    public void Interact()
    {
        GameManager.Instance.SetFlag(GameFlag.FoundHorn);

        DialogueManager.Instance.StartDialogue(new System.Collections.Generic.List<string> { "You found a sparkling seashell." });

        gameObject.SetActive(false);
    }
}