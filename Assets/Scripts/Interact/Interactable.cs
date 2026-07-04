using UnityEngine;

[RequireComponent(typeof(Outline))]
[RequireComponent (typeof(Collider))]
public abstract class Interactable : MonoBehaviour
{
    protected static readonly int ActiveHash = Animator.StringToHash("Active");

    [SerializeField] protected bool isActive = true;
    [SerializeField] private AudioClip interactSound = null;
    public bool IsActive { get => isActive; }
    [ReadOnly] public bool Activation = false;

    protected Animator animator = null;
    private Collider coll = null;
    private Rigidbody rigid = null;
    private Outline outline = null;

    public Rigidbody Rigid { get => rigid; }
    public Collider Coll { get => coll; }

    private AudioSource audioSource = null;

    protected virtual void Awake()
    {
        TryGetComponent(out animator);
        TryGetComponent(out rigid);
        (outline = GetComponent<Outline>()).enabled = false;
        coll = GetComponent<Collider>();
        gameObject.layer = LayerMask.NameToLayer("Interactable");
    }
    protected virtual void Update()
        => outline.enabled =
        GameManager.Instance.Player.HitTarget == this &&
        isActive;
    public virtual void Interact()
    {
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.outputAudioMixerGroup =
                Shared.instance.Sound.Mixer.FindMatchingGroups("SFX")[0];
        }
        Shared.instance.Sound.PlayOneShotSFX(audioSource, interactSound);
    }
    public void SetIsActive(int value)
        => isActive = value > 0;
    public void SetIsActive(bool value)
        => isActive = value;

}
