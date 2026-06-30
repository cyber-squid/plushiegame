using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DialogueState
{
    [TextArea(2, 4)]
    public List<string> dialogueLines;

    public bool requiresFlag;
    public GameFlag requiredFlag;

    public bool setFlag;
    public GameFlag setFlagAfterDialogue;
}