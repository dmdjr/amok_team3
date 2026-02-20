using UnityEngine;
using UnityEngine.SceneManagement;

public class SoundManager : UISingleton<SoundManager>
{
    [SerializeField] private AudioSource bgmAudio;
    [SerializeField] private AudioSource sfxAudio;
    [SerializeField] private AudioClip[] clips;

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

    // 버튼클릭시 효과음
    public void ClickButtonSound(string clipName)
    {
        foreach (var clip in clips)
        {
            if (clip.name == clipName)
            {
                sfxAudio.PlayOneShot(clip);
                return;
            }
        }
        Debug.Log($"{clipName}을 찾을 수 없습니다.");
    }

    // UISinglton 필수 구현
    protected override void OnSceneLoad(Scene scene, LoadSceneMode mode) { }
}
