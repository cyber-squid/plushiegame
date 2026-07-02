using System.Collections.Generic;
using System.Collections;
using TMPro;
using UnityEngine;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    public KeyCode dialogueAdvanceKey = KeyCode.E;

    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TextMeshProUGUI dialogueText;
    [SerializeField] private GameObject continueIndicator;

    private List<string> currentDialogue;
    private int currentLine;

    [SerializeField] private float textSpeed = 0.03f;
    private float dialogueStartTime;

    private Coroutine typingCoroutine;
    private bool isTyping;
    private string currentFullLine;

    public bool IsDialogueActive { get; private set; }

    private void Awake()
    {
        Instance = this;
        dialoguePanel.SetActive(false);
    }

    private void Update()
    {

        if (!IsDialogueActive)
            return;

        if (Time.time - dialogueStartTime < 0.15f)
            return;

        // Advance dialogue with interact key
        if (Input.GetKeyDown(dialogueAdvanceKey))
        {
            AdvanceDialogue();
        }
    }

    public void StartDialogue(List<string> dialogueLines)
    {
        currentDialogue = dialogueLines;
        currentLine = -1;
        IsDialogueActive = true;

        dialoguePanel.SetActive(true);

        dialogueStartTime = Time.time;
        AdvanceDialogue();  

    }

    void ShowCurrentLine()
    {
        currentFullLine = currentDialogue[currentLine];

        // Stop old typing if somehow interrupted
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        typingCoroutine = StartCoroutine(TypeLine());
    }

    void AdvanceDialogue()
    {
        // If still typing, instantly finish current line
        if (isTyping)
        {
            FinishTyping();
            return;
        }

        currentLine++;

        if (currentLine >= currentDialogue.Count)
        {
            EndDialogue();
            return;
        }

        ShowCurrentLine();
    }

    IEnumerator TypeLine()
    {
        isTyping = true;

        dialogueText.text = "";
        continueIndicator.SetActive(false);

        foreach (char letter in currentFullLine)
        {
            dialogueText.text += letter;

            float delay = textSpeed;

            if (letter == '.' || letter == ',' || letter == '!' || letter == '?')
            {
                delay *= 5f;
            }

            yield return new WaitForSeconds(delay);
        }

        isTyping = false;
        continueIndicator.SetActive(true);
    }

    void FinishTyping()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        dialogueText.text = currentFullLine;

        isTyping = false;
        continueIndicator.SetActive(true);
    }

    void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        PlayerInteractHandler.CanInteract = true;

        currentDialogue = null;
        currentLine = 0;

        StartCoroutine(PauseBeforeAllowingDialogueAgain());
    }

    IEnumerator PauseBeforeAllowingDialogueAgain()
    {
        yield return new WaitForSeconds(0.1f);
        IsDialogueActive = false;
    }
}