using UnityEngine;

namespace InventorySystem
{
    public interface IInteractable
    {
        string GetPrompt();
        Vector3 GetPromptPosition();
        bool CanInteract(GameObject interactor);
        void Interact(GameObject interactor);
    }
}