using System;
using System.Collections.Generic;
using UnityEngine;

namespace DetectiveGame.Clues
{
    public class ClueManager : MonoBehaviour
    {
        public static ClueManager Instance { get; private set; }

        [Header("Clues Database")]
        [SerializeField] private List<Clue> discoveredClues = new List<Clue>();

        public event Action<Clue> OnClueDiscovered;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        /// <summary>
        /// Adds a clue to the discovered list and triggers the UI and animation.
        /// </summary>
        public void DiscoverClue(Clue clue)
        {
            if (clue == null) return;

            if (discoveredClues.Contains(clue))
            {
                Debug.Log($"Clue '{clue.clueName}' was already discovered.");
                return;
            }

            discoveredClues.Add(clue);
            Debug.Log($"NEW CLUE DISCOVERED: {clue.clueName} - {clue.description}");

            // Trigger animation or VFX if configured
            OnClueDiscovered?.Invoke(clue);
        }

        public bool IsClueDiscovered(string clueID)
        {
            return discoveredClues.Exists(c => c.clueID == clueID);
        }

        public List<Clue> GetDiscoveredClues()
        {
            return new List<Clue>(discoveredClues);
        }
    }
}
