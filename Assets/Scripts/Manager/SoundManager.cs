using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : Singleton<SoundManager> {
    private int audioSourceNum = 10;
    private List<AudioSource> audioSourceList;

    protected override void OnAwake() {
        audioSourceList = new List<AudioSource>();
        for (int i = 0; i < audioSourceNum; i++) {
            audioSourceList.Add(gameObject.AddComponent<AudioSource>());
        }
    }

    private AudioSource GetNotPlayingAudioSource() {
        foreach (AudioSource audioSource in audioSourceList) {
            if (!audioSource.isPlaying) return audioSource;
        }
        return null;
    }

    public void Play(AudioClip clip) {
        // DebugUtility.Log("play", clip);
        AudioSource audioSource = GetNotPlayingAudioSource();
        if (audioSource != null) {
            audioSource.clip = clip;
            audioSource.Play();
            // audioSource.PlayOneShot(clip);
        }
    }
}
