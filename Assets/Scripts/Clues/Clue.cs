using UnityEngine;

namespace DetectiveGame.Clues
{
    [CreateAssetMenu(fileName = "New Clue", menuName = "Detective Game/Clue")]
    public class Clue : ScriptableObject
    {
        [Header("Clue Identity")]
        public string clueID;
        public string clueName;
        
        [TextArea(3, 10)]
        public string description;

        [Header("Visual Representation")]
        public Sprite icon;
        public Sprite detailedViewImage; // High-res image when inspecting closely

        [Header("Clue Attributes")]
        public bool isCritical; // Is this required to solve the mystery?
        public string relatedSuspectID; // Suspect associated with this clue

        [Header("Animation Reference")]
        public string discoveryAnimationTrigger = "ClueDiscovered"; // Trigger name for discovery animation
    }
}
