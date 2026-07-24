using UnityEngine;
using DetectiveGame.Core;

namespace DetectiveGame.Clues
{
    [RequireComponent(typeof(Collider2D))] // Assumes 2D gameplay, change to Collider for 3D
    public class InteractiveObject : MonoBehaviour
    {
        [Header("Clue Config")]
        [SerializeField] private Clue associatedClue;
        
        [Header("Animation & Visuals")]
        [SerializeField] private Animator objectAnimator;
        [SerializeField] private string hoverAnimation = "ItemHighlight";
        [SerializeField] private string interactAnimation = "ItemInteract";
        
        [Header("VFX & SFX")]
        [SerializeField] private GameObject sparklesVFX;
        [SerializeField] private AudioClip discoverySFX;

        private void OnMouseEnter()
        {
            // Only highlight if we are in Exploration mode
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Exploring) return;

            if (objectAnimator != null && !string.IsNullOrEmpty(hoverAnimation))
            {
                objectAnimator.Play(hoverAnimation);
            }
        }

        private void OnMouseExit()
        {
            if (objectAnimator != null)
            {
                objectAnimator.Play("Idle");
            }
        }

        private void OnMouseDown()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Exploring) return;

            Interact();
        }

        public void Interact()
        {
            Debug.Log($"Interacted with: {gameObject.name}");

            if (objectAnimator != null && !string.IsNullOrEmpty(interactAnimation))
            {
                objectAnimator.Play(interactAnimation);
            }

            // Play SFX
            if (discoverySFX != null)
            {
                AudioSource.PlayClipAtPoint(discoverySFX, Camera.main.transform.position);
            }

            // Spawn visual effect
            if (sparklesVFX != null)
            {
                Instantiate(sparklesVFX, transform.position, Quaternion.identity);
            }

            // Register discovery
            if (associatedClue != null && ClueManager.Instance != null)
            {
                ClueManager.Instance.DiscoverClue(associatedClue);
            }

            // Disable further interactions if it's a one-time clue
            GetComponent<Collider2D>().enabled = false;
        }
    }
}
