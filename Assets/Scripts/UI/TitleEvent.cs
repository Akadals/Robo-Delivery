using UnityEngine;
using static Enums;
public class TitleEvent : MonoBehaviour
{
    public void Play()
        => Shared.instance.Scene.ChangeScene(1);
    public void Option()
        => Shared.instance.Popup.Push(Popups.Option);
    public void Quit()
        => Shared.instance.Popup.Push(Popups.Quit);
    public void Pop()
        => Shared.instance.Popup.Pop();

    private void Start()
        => Shared.instance.Sound.PlayBGM(0);
}
