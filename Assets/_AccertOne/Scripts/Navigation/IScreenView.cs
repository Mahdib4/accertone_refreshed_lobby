namespace AccertOne.Navigation
{
    public interface IScreenView
    {
        LobbyScreenId ScreenId { get; }
        void Show(bool instant = false);
        void Hide(bool instant = false);
        bool HandleBackRequest();
    }
}
