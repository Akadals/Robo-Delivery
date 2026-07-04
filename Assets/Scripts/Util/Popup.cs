using UnityEngine;
using static Enums;
public class Popup : MonoBehaviour
{
    [SerializeField] private Popups myPopup = Popups.None;
    public Popups MyPopup { get => myPopup; }
}
