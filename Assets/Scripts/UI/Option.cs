using UnityEngine;
using UnityEngine.UI;
using static Enums;

public class Option : MonoBehaviour
{
    [SerializeField] private Slider masterVolume = null;
    [SerializeField] private Slider bgmVolume = null;
    [SerializeField] private Slider sfxVolume = null;
    [SerializeField] private Slider uiVolume = null;

    private void Start()
    {
        masterVolume.value =
            Shared.instance.Sound.Volumes[SoundType.Master];
        bgmVolume.value =
            Shared.instance.Sound.Volumes[SoundType.BGM];
        sfxVolume.value =
            Shared.instance.Sound.Volumes[SoundType.SFX];
        uiVolume.value =
            Shared.instance.Sound.Volumes[SoundType.UI];



        masterVolume.onValueChanged.AddListener((value) =>
        Shared.instance.Sound.SetVolume(SoundType.Master, value));
        bgmVolume.onValueChanged.AddListener((value) =>
        Shared.instance.Sound.SetVolume(SoundType.BGM, value));
        sfxVolume.onValueChanged.AddListener((value) =>
        Shared.instance.Sound.SetVolume(SoundType.SFX, value));
        uiVolume.onValueChanged.AddListener((value) =>
        Shared.instance.Sound.SetVolume(SoundType.UI, value));
    }
}
