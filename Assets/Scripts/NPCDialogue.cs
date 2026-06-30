using System.Collections.Generic;
using UnityEngine;

public class NPCDialogue : MonoBehaviour, IInteractable
{
    [SerializeField] private List<DialogueState> dialogueStates;

    public void Interact()
    {
        // Don't restart conversation if one is active
        if (DialogueManager.Instance.IsDialogueActive)
            return;

        foreach (DialogueState state in dialogueStates)
        {
            bool valid = true;

            // dialogue needs to be ordered by what has the most longterm requirements i guess
            // a dialogue with no requirements will proc last
            if (state.requiresFlag)
            {
                valid = GameManager.Instance.HasFlag(state.requiredFlag);
            }

            if (valid)
            {
                DialogueManager.Instance.StartDialogue(state.dialogueLines);
                PlayerInteractHandler.CanInteract = false;

                // Set flag 
                if (state.setFlag)
                {
                    GameManager.Instance.SetFlag(state.setFlagAfterDialogue);
                }

                break;
            }
        }
    }
}