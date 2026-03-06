namespace BlackLedger.Systems
{
    public interface IInteractable
    {
        bool CanInteract(PlayerContext ctx);
        string GetPromptText();
        void Interact(PlayerContext ctx);
    }
}
