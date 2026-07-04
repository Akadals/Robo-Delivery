using Cysharp.Threading.Tasks;
using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using static Enums;

[RequireComponent(typeof(CharacterController))]
public class PlayerBase : MonoBehaviour
{
    private CharacterController     characterController     = null;
    private CinemachineCamera       cinemachineCamera       = null;
    private Transform               cameraTarget            = null;
    private Transform               socket                  = null;
    
    private UniTask                 lerpTask                = UniTask.CompletedTask;
    private RaycastHit              hit;

    [Header("ReadOnly Variables")]
    [SerializeField, ReadOnly] private bool             isMoveable          = false;
    [SerializeField, ReadOnly] private Vector2          inputDirection      = Vector2.zero;
    [SerializeField, ReadOnly] private Vector2          rotateDirection     = Vector2.zero;
    [Space(10)]
    [SerializeField, ReadOnly] private float            currentSpeed        = 1.0f;
    [SerializeField, ReadOnly] private float            currentStamina      = 100.0f;
    [SerializeField, ReadOnly] private bool             isSprint            = false;
    [SerializeField, ReadOnly] private float            targetFOV           = 60.0f;
    [Space(10)]
    [SerializeField, ReadOnly] private Interactable     holdItem            = null;
    [SerializeField, ReadOnly] private Interactable     hitTarget           = null;
    [Header("Modifiable Variables")]
    [SerializeField] private float      defaultSpeed        = 1.0f;
    [SerializeField] private float      sprintSpeed         = 2.0f;
    [SerializeField] private float      maxStamina          = 100.0f;
    [SerializeField] private float      staminaDrainRate    = 1.0f;
    [SerializeField] private float      staminaRegenRate    = 1.0f;
    [SerializeField] private Image      staminaUI           = null;
    [Space(10)]
    [SerializeField] private float      sensitivity         = 100.0f;
    [SerializeField] private float      scrollSensitivity   = 100.0f;
    [SerializeField] private Vector2    cameraTargetClamp   = Vector2.zero;
    [SerializeField] private float      pitchYDivid         = 0.2f;
    [Space(10)]
    [SerializeField] private float      raycastDistance     = 5.0f;

    public bool             IsMoveable          { get => isMoveable; }
    public Transform        Socket              { get => socket; }
    public Interactable     HoldItem            { get => holdItem; }
    public Interactable     HitTarget           { get => hitTarget; }
    public float            CurrentSpeed        { get => currentSpeed; }
    public float            DefaultSpeed        { get => defaultSpeed; }
    public float            SprintSpeed         { get => sprintSpeed; }
    public float            MaxStamina          {  get => maxStamina; }
    public float            StaminaDrainRate    {  get => staminaDrainRate; }
    public float            StaminaRegenRate    {  get => staminaRegenRate; }
    public float            RayCastDistance     { get => raycastDistance; }

    protected virtual void Awake()
    {
        characterController     = GetComponent<CharacterController>();
        cinemachineCamera       = transform.GetChild(0).GetComponent<CinemachineCamera>();
        socket                  = cinemachineCamera.transform.GetChild(0);
        cameraTarget            = transform.GetChild(1);
        currentSpeed            = defaultSpeed;
    }
    #region Input
    public void OnMovement(InputAction.CallbackContext ctx)
        => inputDirection = ctx.ReadValue<Vector2>();
    public void OnSprint(InputAction.CallbackContext ctx)
    {
        if (ctx.started && currentStamina >= 0.0f)
            isSprint = true;
        else if (ctx.canceled)
            isSprint = false;
    }
    public void OnRotate(InputAction.CallbackContext ctx)
        => rotateDirection = ctx.ReadValue<Vector2>();
    public void OnScroll(InputAction.CallbackContext ctx)
    {
        targetFOV -= ctx.ReadValue<Vector2>().y * 5;
        targetFOV = Mathf.Clamp(targetFOV, 20, 90);
    }
    public void OnInteract(InputAction.CallbackContext ctx)
    {
        if (!hitTarget) return;
        if (ctx.canceled && hitTarget.IsActive)
            hitTarget.Interact();
    }
    public async void OnDrop(InputAction.CallbackContext ctx)
    {
        if (holdItem != null && ctx.canceled)
        {
            if (holdItem.TryGetComponent<ProductInstance>(out var comp1) &&
                !lerpTask.Status.IsCompleted())
                await lerpTask;
            else if (holdItem.TryGetComponent<BoxInstance>(out var comp2) &&
                !lerpTask.Status.IsCompleted())
                await lerpTask;
            holdItem.transform.parent = null;
            holdItem.Coll.enabled = true;
            holdItem.Rigid.constraints = RigidbodyConstraints.None;
            holdItem.Rigid.useGravity = true;

            holdItem.SetIsActive(true);

            holdItem = null;
        }
    }
    public void OnPause(InputAction.CallbackContext ctx)
    {
        if (ctx.canceled)
        {
            if (Shared.instance.Popup.Peek == Popups.None)
            {
                Shared.instance.Popup.Push(Popups.Menu);
                GameManager.Instance.MouseLock(false);
            }
            else
            {
                if (Shared.instance.Popup.Peek == Popups.RoundSummary ||
                    Shared.instance.Popup.Peek == Popups.GameOver) return;
                Shared.instance.Popup.Pop();
                if (Shared.instance.Popup.Peek == Popups.None)
                    GameManager.Instance.MouseLock(true);
            }
        }
    }
    #endregion
    public void SetMoveable(bool value)
        => isMoveable = value;
    public void SetHoldItem(Interactable item)
    {
        holdItem = item;
        if (item == null) return;
        item.transform.parent = socket;
        lerpTask = Util.LerpToTarget(
            holdItem.transform,
            Vector3.zero,
            Vector3.zero).Preserve();
    }
    public void SetMaxStamina(float value)
        => maxStamina = value;
    public void SetStaminaRegenRate(float value)
        => staminaRegenRate = value;
    protected void UpdateStamina()
    {
        if (currentStamina == 0.0f) isSprint = false;
        currentSpeed = isSprint ? sprintSpeed : defaultSpeed;
        if (inputDirection != Vector2.zero && isSprint)
            currentStamina -= staminaDrainRate;
        else if (!isSprint) currentStamina += staminaRegenRate;
        currentStamina = Mathf.Clamp(currentStamina, 0f, maxStamina);
        float target = currentStamina / maxStamina;
        staminaUI.fillAmount = Mathf.MoveTowards(
                staminaUI.fillAmount,
                target,
                staminaDrainRate * Time.deltaTime);
    }
    protected void Move()
    {
        Vector3 direction =
            transform.right * inputDirection.x +
            transform.forward * inputDirection.y;

        characterController.Move(
            currentSpeed * 
            Time.deltaTime * 
            Vector3.ClampMagnitude(direction, 1f));

        if (!characterController.isGrounded)
            transform.position = new(
                transform.position.x, 
                1.28f, 
                transform.position.z);
    }
    protected void Rotate()
    {
        if (Mathf.Abs(rotateDirection.x) > 0)
            transform.Rotate(
                rotateDirection.x * 
                Time.deltaTime * 
                sensitivity * 
                Vector3.up);

        if (Mathf.Abs(rotateDirection.y) > 0)
        {
            cameraTarget.localPosition +=
                pitchYDivid * 
                rotateDirection.y * 
                sensitivity * 
                Time.deltaTime * 
                Vector3.up;

            Vector3 pos = cameraTarget.localPosition;

            pos.y = Mathf.Clamp(
                pos.y,
                cameraTargetClamp.x,
                cameraTargetClamp.y);

            cameraTarget.localPosition = pos;
        }
    }
    protected void Zoom()
    {
        cinemachineCamera.Lens.FieldOfView =
            Mathf.Lerp(
                cinemachineCamera.Lens.FieldOfView,
                targetFOV, 
                Time.deltaTime * 
                scrollSensitivity);
    }
    protected void RayCasting()
    {
        Debug.DrawRay(cinemachineCamera.transform.position, 
            cinemachineCamera.transform.forward * 
            raycastDistance, 
            Color.red);

        if (Physics.Raycast(
            cinemachineCamera.transform.position,
            cinemachineCamera.transform.forward,
            out hit,
            raycastDistance, 
            LayerMask.GetMask("Interactable")))
        {
            var target = hit.collider.GetComponent<Interactable>();
            if (target.IsActive)
                hitTarget = hit.collider.GetComponent<Interactable>();
        }
        else hitTarget = null;
    }
}


