using UnityEngine;
using SheruBhai.Core;

namespace SheruBhai.Interaction
{
    /// <summary>
    /// Simple milestone-1 interactable landmark for testing touch context prompts and actions.
    /// </summary>
    public class LandmarkInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private string promptLabel = "Inspect Navapur Monument";
        [SerializeField] private string inspectMessage = "Welcome to Old Navapur Prototype District, Sheru Bhai!";

        public string InteractionPrompt => promptLabel;

        public void Interact()
        {
            GameEvents.Notify(inspectMessage);
        }
    }
}
