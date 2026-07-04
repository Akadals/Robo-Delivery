using static Enums;

public class PlayerController : PlayerBase
{
    protected override void Awake() => base.Awake();

    private void Update()
    {
        SetMoveable(Shared.instance.Popup.Peek == Popups.None);
        if (!IsMoveable) return;
        Move();
        Rotate();
        RayCasting();
        Zoom();
        UpdateStamina();
    }
}
