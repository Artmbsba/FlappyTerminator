using System;

public class EndGameScreen : Window
{
    public event Action RestartButtonCliced;

    public override void Close()
    {
        WindowGroup.alpha = 0f;
        WindowGroup.blocksRaycasts = false;
        ActionButton.interactable = false;
    }

    public override void Open()
    {
        WindowGroup.alpha = 1.0f;
        WindowGroup.blocksRaycasts = true;
        ActionButton.interactable = true;
    }

    protected override void OnButtonClick()
    {
        RestartButtonCliced?.Invoke();
    }
}