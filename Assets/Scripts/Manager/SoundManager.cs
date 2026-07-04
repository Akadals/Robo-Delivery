using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Audio;
using static Enums;
public class SoundManager : MonoBehaviour
{
    private readonly Dictionary<SoundType, AudioSource> audioSources    = new();
    private readonly Dictionary<SoundType, float>       volumes         = new();
    public Dictionary<SoundType, float>                 Volumes         { get => volumes; }
    
    [SerializeField] private AudioMixer mixer = null;
    public AudioMixer Mixer { get => mixer; }

    private List<AudioClip> bgms = null;
    public void Initialize()
    {
        bgms = Resources.LoadAll<AudioClip>("Sound/BGM").ToList();

        audioSources.Add(SoundType.BGM, gameObject.AddComponent<AudioSource>());
        audioSources.Add(SoundType.UI, gameObject.AddComponent<AudioSource>());

        volumes.Add(SoundType.Master, 100.0f);
        volumes.Add(SoundType.BGM, 100.0f);
        volumes.Add(SoundType.SFX, 100.0f);
        volumes.Add(SoundType.UI, 100.0f);

        audioSources[SoundType.BGM].outputAudioMixerGroup =
            mixer.FindMatchingGroups("BGM")[0];
        audioSources[SoundType.UI].outputAudioMixerGroup =
            mixer.FindMatchingGroups("UI")[0];

        audioSources[SoundType.BGM].loop = true;
        audioSources[SoundType.BGM].clip = bgms[0];
    }
    public void PlayBGM(int index)
    {
        index = Mathf.Clamp(index, 0, bgms.Count);
        audioSources[SoundType.BGM].clip = bgms[index];
        audioSources[SoundType.BGM].Play();
    }
    public void PlayOneShotUI(AudioClip clip)
        => audioSources[SoundType.UI].PlayOneShot(clip);
    public void PlayOneShotSFX(AudioSource source, AudioClip clip)
        => source.PlayOneShot(clip);
    public async UniTask PadeBGM(bool activation, float duration)
    {
        while (true)
        {
            await UniTask.WaitForEndOfFrame();
            var result = Mathf.MoveTowards(
                audioSources[SoundType.BGM].volume,
                activation ? 0.0f : 1.0f,
                duration * Time.deltaTime);
            audioSources[SoundType.BGM].volume = result;
            if (audioSources[SoundType.BGM].volume == (activation ? 0.0f : 1.0f))
            {
                if (activation) audioSources[SoundType.BGM].Stop();
                return;
            }
        }
    }
    public void Stop(SoundType type)
        => audioSources[type].Stop();
    public void SetVolume(SoundType type, float volume)
    {
        mixer.SetFloat(type.ToString(), VolumeToDecibel(volume));
        volumes[type] = volume;
    }
    public static float VolumeToDecibel(float volume)
        => Mathf.Log10(Mathf.Max(volume / 100f, 0.0001f)) * 20f;
}
