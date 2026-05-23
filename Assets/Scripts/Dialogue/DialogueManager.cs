using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [SerializeField] private GameObject dialogueCanvas;
    [SerializeField] private DialoguePortraitAnimator portraitAnimator;
    [SerializeField] private Animator playerPortraitAnimator;
    [SerializeField] private float typingSpeed = 0.05f;

    // References to the UI elements
    [SerializeField] private TMP_Text nameLeftText;
    [SerializeField] private TMP_Text dialogueLeftText;
    [SerializeField] private Image portraitLeftImage;
    [SerializeField] private TMP_Text nameRightText;
    [SerializeField] private TMP_Text dialogueRightText;
    [SerializeField] private Image portraitRightImage;
    [SerializeField] private Sprite playerPortrait;

    private Queue<DialogueSentence> sentenceQueue;
    private bool playerIsOnRight = false;
    private Coroutine typingCoroutine;
    private bool isDisplayingSentence = false;  // Indicates if a sentence is being displayed

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void StartDialogue(D_DialogueState dialogue, bool playerIsOnRight, int sectionIndex)
    {
        Debug.Log($"Starting dialogue for {dialogue.characterName}, Section Index: {sectionIndex}");
        this.playerIsOnRight = playerIsOnRight;

        if (sectionIndex < 0 || sectionIndex >= dialogue.sections.Count)
        {
            Debug.LogError("Invalid section index");
            return;
        }

        // Clear the textboxes before starting the new dialogue
        dialogueLeftText.text = "";
        dialogueRightText.text = "";

        // Load the section and log details
        LoadSection(dialogue.sections[sectionIndex]);
        Debug.Log($"Section {sectionIndex} loaded with {dialogue.sections[sectionIndex].sentences.Count} sentences");

        // Set up the portrait animator and UI
        Animator playerAnimatorComponent = playerIsOnRight ? portraitRightImage.GetComponent<Animator>() : portraitLeftImage.GetComponent<Animator>();
        portraitAnimator.SetPlayerAnimator(playerAnimatorComponent);

        Animator npcAnimator = playerIsOnRight ? portraitLeftImage.GetComponent<Animator>() : portraitRightImage.GetComponent<Animator>();
        portraitAnimator.SetNPCAnimator(npcAnimator, dialogue.npcPortraitAnimator);

        // Set up dialogue UI, animators, and canvas
        SetupDialogueUI(dialogue);
        EnableDialogueCanvas();
    }

    public void PreLoadDialogue(D_DialogueState dialogue, bool playerIsOnRight, int sectionIndex)
    {
        this.playerIsOnRight = playerIsOnRight;

        if (sectionIndex < 0 || sectionIndex >= dialogue.sections.Count)
        {
            Debug.LogError("Invalid section index");
            return;
        }

        // Pre-load the sentences and configure the dialogue UI
        LoadSection(dialogue.sections[sectionIndex]);
        SetupDialogueUI(dialogue);

        // Enable and then immediately disable the canvas to pre-load the UI components
        dialogueCanvas.SetActive(true);
        Canvas.ForceUpdateCanvases();  // Force canvas update to reflect changes
        dialogueCanvas.SetActive(false);  // Hide the canvas until actual dialogue starts
    }


    private void LoadSection(DialogueSection section)
    {
        if (section == null)
        {
            Debug.LogError("DialogueSection is null in LoadSection!");
            return;
        }

        sentenceQueue = new Queue<DialogueSentence>(section.sentences);
        if (sentenceQueue == null || sentenceQueue.Count == 0)
        {
            Debug.LogError("SentenceQueue is null or empty in LoadSection!");
        }
    }

    public void EnableDialogueCanvas()
    {
        if (dialogueCanvas != null)
        {
            dialogueCanvas.SetActive(true);
        }

        DisplayCurrentSentence();
    }

    public void DisableDialogueCanvas()
    {
        if (dialogueCanvas != null)
        {
            dialogueCanvas.SetActive(false);
        }
    }

    public void DisplayNextSentence()
    {
        if (sentenceQueue == null)
        {
            Debug.LogError("SentenceQueue is null in DisplayNextSentence!");
            return;
        }

        if (sentenceQueue.Count > 0)
        {
            sentenceQueue.Dequeue();
            DisplayCurrentSentence();
        }

        if (sentenceQueue.Count == 0)
        {
            dialogueLeftText.text = "";
            dialogueRightText.text = "";
            DisableDialogueCanvas();
        }
    }

    public bool IsDialogueComplete()
    {
        return sentenceQueue == null || sentenceQueue.Count == 0;
    }

    private void SetupDialogueUI(D_DialogueState dialogue)
    {
        if (playerIsOnRight)
        {
            nameLeftText.text = dialogue.characterName;
            nameRightText.text = ""; // Clear player name on the right

            Animator npcAnimatorComponent = portraitLeftImage.GetComponent<Animator>();
            if (npcAnimatorComponent != null && dialogue.npcPortraitAnimator != null)
            {
                npcAnimatorComponent.runtimeAnimatorController = dialogue.npcPortraitAnimator;
            }

            Animator playerAnimatorComponent = portraitRightImage.GetComponent<Animator>();
            if (playerAnimatorComponent != null && playerPortraitAnimator != null)
            {
                playerAnimatorComponent.runtimeAnimatorController = playerPortraitAnimator.runtimeAnimatorController;
            }

            FlipImageIfNeeded(portraitLeftImage, false); // NPC portrait
            FlipImageIfNeeded(portraitRightImage, false); // Player portrait

            if (sentenceQueue.Count > 0)
            {
                DisplayCurrentSentence();
            }
        }
        else
        {
            nameRightText.text = dialogue.characterName;
            nameLeftText.text = ""; // Clear player name on the left

            Animator npcAnimatorComponent = portraitRightImage.GetComponent<Animator>();
            if (npcAnimatorComponent != null && dialogue.npcPortraitAnimator != null)
            {
                npcAnimatorComponent.runtimeAnimatorController = dialogue.npcPortraitAnimator;
            }

            Animator playerAnimatorComponent = portraitLeftImage.GetComponent<Animator>();
            if (playerAnimatorComponent != null && playerPortraitAnimator != null)
            {
                playerAnimatorComponent.runtimeAnimatorController = playerPortraitAnimator.runtimeAnimatorController;
            }

            FlipImageIfNeeded(portraitRightImage, true); // NPC portrait
            FlipImageIfNeeded(portraitLeftImage, true);  // Player portrait

            if (sentenceQueue.Count > 0)
            {
                DisplayCurrentSentence();
            }
        }
    }

    private IEnumerator TypeSentence(string sentence, TMP_Text dialogueText)
    {
        isDisplayingSentence = true;  // Set to true when sentence is being typed
        dialogueText.text = "";

        foreach (char letter in sentence.ToCharArray())
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        isDisplayingSentence = false;  // Set to false after sentence is fully revealed
    }

    public bool IsDisplayingSentence()
    {
        return isDisplayingSentence;
    }

    public void FullyRevealSentence()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);  // Stop the typing coroutine
            DialogueSentence currentSentence = sentenceQueue.Peek();

            // Directly set the full sentence in the dialogue text
            if (playerIsOnRight)
            {
                dialogueLeftText.text = currentSentence.sentenceText;
            }
            else
            {
                dialogueRightText.text = currentSentence.sentenceText;
            }

            isDisplayingSentence = false;  // Mark sentence as fully revealed
        }
    }

    private void DisplayCurrentSentence()
    {
        if (sentenceQueue.Count > 0)
        {
            DialogueSentence currentSentence = sentenceQueue.Peek();

            // Determine if the NPC is shocked based on the npcAnimationTrigger
            bool isShocked = currentSentence.npcAnimationTrigger == "isShocked";

            // Update the animations, passing the shocked state
            portraitAnimator.UpdatePortraitAnimations(currentSentence.playerAnimationTrigger, currentSentence.npcAnimationTrigger, isShocked);

            // Start typing the current sentence
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
            }

            if (playerIsOnRight)
            {
                typingCoroutine = StartCoroutine(TypeSentence(currentSentence.sentenceText, dialogueLeftText));
            }
            else
            {
                typingCoroutine = StartCoroutine(TypeSentence(currentSentence.sentenceText, dialogueRightText));
            }
        }
    }

    private void FlipImageIfNeeded(Image image, bool flip)
    {
        image.rectTransform.localScale = flip ? new Vector3(-1, 1, 1) : new Vector3(1, 1, 1);
    }
}
