using UnityEngine;
using SheruBhai.Interaction;
using SheruBhai.Economy;
using SheruBhai.Core;

namespace SheruBhai.NPC
{
    public class NpcGiftReceiver : MonoBehaviour, IInteractable
    {
        [SerializeField] private Wallet wallet;
        [SerializeField, Min(1)] private long defaultGiftAmount = 1000;
        [SerializeField] private string npcDisplayName = "City Resident";

        public string InteractionPrompt => $"Press E to talk to {npcDisplayName}";

        public void Interact()
        {
            if (wallet == null)
            {
                GameEvents.Notify("Wallet reference is missing.");
                return;
            }

            if (wallet.TryGiveCash(defaultGiftAmount))
                GameEvents.Notify($"{npcDisplayName} received ₹{defaultGiftAmount:N0}. Thank you, Sheru Bhai!");
            else
                GameEvents.Notify("Not enough cash for this gift.");
        }
    }
}
