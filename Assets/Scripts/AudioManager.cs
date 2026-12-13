using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioClip[] audioClips; // Array to hold footstep audio clips

    public AudioClip backgroundMusic; // Background music clip

    public AudioClip menuMusic; // Music for Menu

    public List<AudioSource> audioSources = new List<AudioSource>(); // List to hold audio sources for pooling
    private int currentClipIndex = 0; // Index to keep track of the current audio clip

    public AudioSource bgMusicSource;
    public AudioSource menuMusicSource;

    public static AudioManager Instance { get; private set; }

    private void Awake()
    {
        Instance = this;

        bgMusicSource = gameObject.AddComponent<AudioSource>();
        menuMusicSource = gameObject.AddComponent<AudioSource>();

        // Preload footstep audio sources
        for (int i = 0; i < audioClips.Length; i++)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.clip = audioClips[i];
            audioSources.Add(source);
        }

        bgMusicSource.loop = true;
        bgMusicSource.clip = backgroundMusic;

        menuMusicSource.loop = true;
        menuMusicSource.clip = menuMusic;


    }

    public void BackgroundMusic()
    {
        bgMusicSource.Play(); // Start playing background music
    }

    public void MenuMusic()
    {
        menuMusicSource.Play(); // Start playing Menu music

    }

    public void PlayFootStepSound(float playbackSpeed)
    {
        if (currentClipIndex >= audioSources.Count)
        {
            currentClipIndex = 0; // Reset index if it exceeds the number of audio sources
        }

        AudioSource source = audioSources[currentClipIndex];
        source.pitch = playbackSpeed; // Adjust playback speed (pitch)
        source.Play(); // Play the assigned audio clip
        currentClipIndex++; // Move to the next audio clip index
    }
}
