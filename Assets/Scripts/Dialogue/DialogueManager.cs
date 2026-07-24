using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine;
using TMPro; // Highly recommended for clean animated texts
using System;

namespace DetectiveGame.Dialogue
{
    [System.Serializable]
    public struct DialogueLine
    {
        public string speakerName;
        [TextArea(2, 5)]
        public string sentence;
        public Sprite speakerAvatar;
        public string animationStateName; // Trigger character reactions (angry, nervous, laughing)
    }

    public class DialogueManager : MonoBehaviour
    {
        public static DialogueManager Instance { get; private set; }

        [Header("UI References")]
        [SerializeField] private GameObject dialoguePanel;
        [SerializeField] private TextMeshProUGUI nameText;
        [SerializeField] private TextMeshProUGUI dialogueText;
        [SerializeField] private UnityEngine.UI.Image avatarImage;

        [Header("Dialogue Animation Settings")]
        [SerializeField] private float typingSpeed = 0.03f;
        [SerializeField] private Animator characterAnimator; // To sync visual expressions with text

        private Queue<DialogueLine> dialogueQueue = new Queue<DialogueLine>();
        private bool isTyping = false;
        private DialogueLine currentLine;

        public event Action OnDialogueEnd;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void StartDialogue(List<DialogueLine> dialogueLines)
        {
            dialogueQueue.Clear();

            foreach (DialogueLine line in dialogueLines)
            {
                dialogueQueue.Enqueue(line);
            }

            if (dialoguePanel != null) dialoguePanel.SetActive(true);
            DisplayNextSentence();
        }

        public void DisplayNextSentence()
        {
            if (isTyping)
            {
                // If user clicks while typing, instantly show the full text
                StopAllCoroutines();
                dialogueText.text = currentLine.sentence;
                isTyping = false;
                return;
            }

            if (dialogueQueue.Count == 0)
            {
                EndDialogue();
                return;
            }

            currentLine = dialogueQueue.Dequeue();
            nameText.text = currentLine.speakerName;
            
            if (avatarImage != null && currentLine.speakerAvatar != null)
            {
                avatarImage.sprite = currentLine.speakerAvatar;
                avatarImage.gameObject.SetActive(true);
            }
            else if (avatarImage != null)
            {
                avatarImage.gameObject.SetActive(false);
            }

            // Play specific animation state on suspect if provided
            if (characterAnimator != null && !string.IsNullOrEmpty(currentLine.animationStateName))
            {
                characterAnimator.Play(currentLine.animationStateName);
            }

            StartCoroutine(TypeSentence(currentLine.sentence));
        }

        private IEnumerator TypeSentence(string sentence)
        {
            dialogueText.text = "";
            isTyping = true;

            foreach (char letter in sentence.ToCharArray())
            {
                dialogueText.text += letter;
                // Add a small typewriter audio pitch fluctuation here if needed
                yield return new WaitForSeconds(typingSpeed);
            }

            isTyping = false;
        }

        private void EndDialogue()
        {
            if (dialoguePanel != null) dialoguePanel.SetActive(false);
            Debug.Log("Dialogue sequence has finished.");
            OnDialogueEnd?.Invoke();
        }
    }
}
