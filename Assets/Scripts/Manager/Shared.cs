using UnityEngine;
[RequireComponent (typeof(PopupManager))]
[RequireComponent (typeof(InputManager))]
[RequireComponent(typeof(SoundManager))]
[RequireComponent(typeof(SceneManager))]
public class Shared : MonoBehaviour
{
    public static Shared instance = null;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this);
            gameObject.name = "@Shared";
            Initialize();
        }
        else
        {
            if (GameManager.Instance != null) Destroy(GameManager.Instance.gameObject);
            Destroy(gameObject);
        }
    }

    private PopupManager    m_popup     = null;
    private InputManager    m_input     = null;
    private SoundManager    m_sound     = null;
    private SceneManager    m_scene     = null;
    public PopupManager     Popup       { get => m_popup; }
    public InputManager     Input       { get => m_input; }
    public SoundManager     Sound       { get => m_sound; }
    public SceneManager     Scene       { get => m_scene; }

    private void Initialize()
    {
        m_popup = GetComponent<PopupManager>();
        m_popup.Initialize();

        m_input = GetComponent<InputManager>();
        m_input.Initialize();

        m_sound = GetComponent<SoundManager>();
        m_sound.Initialize();

        m_scene = GetComponent<SceneManager>();
        m_scene.Initialize();
    }
}
