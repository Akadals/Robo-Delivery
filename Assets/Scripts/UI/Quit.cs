using UnityEngine;

public class Quit : MonoBehaviour
{
    public void QuitGame()
        => Application.Quit();
    public void PlayMore()
        => Shared.instance.Popup.Pop();
}
