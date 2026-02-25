using UnityEngine;
using UnityEngine.SceneManagement;

public class SoundManager : UISingleton<SoundManager>
{
    public enum SoundType { Close, Place, Button } // 닫기, 착수, 그외버튼

    [SerializeField] private AudioClip[] closeClips;
    [SerializeField] private AudioClip[] placeClips;
    [SerializeField] private AudioClip[] buttonClips;

    [SerializeField] private AudioSource bgmAudio;
    [SerializeField] private AudioSource sfxAudio;

    public void PlaySFX(SoundType type)
    {
        AudioClip[] clipType = null;

        switch (type)
        {
            case SoundType.Close: clipType = closeClips;
                break;
            case SoundType.Place: clipType = placeClips;
                break;
            case SoundType.Button: clipType = buttonClips;
                break;
        }

        if (clipType == null || clipType.Length == 0)
        {
            Debug.Log("효과음 없음");
            return;
        }

        int randomIndex = Random.Range(0, clipType.Length);
        sfxAudio.PlayOneShot(clipType[randomIndex]);
    }

    // BGM 볼륨제어
    public void BgmVolume(float volume)
    {
        if (bgmAudio != null)
            bgmAudio.volume = volume;
    }
    // 효과음 볼륨제어
    public void SfxVolume(float volume)
    {
        if (sfxAudio != null)
            sfxAudio.volume = volume;
    }

    public float GetBgmVolume() => bgmAudio != null ? bgmAudio.volume : 0.1f;
    public float GetSfxVolume() => sfxAudio != null ? sfxAudio.volume : 0.1f;

    // UISinglton 필수 구현
    protected override void OnSceneLoad(Scene scene, LoadSceneMode mode) { }
}
