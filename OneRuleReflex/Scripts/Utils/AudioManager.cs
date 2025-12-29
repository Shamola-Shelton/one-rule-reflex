using UnityEngine;
using System.Collections.Generic;

namespace OneRule.Core
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Sound Effects")]
        [SerializeField] private AudioClip deathSound;
        [SerializeField] private AudioClip ruleChangeSound;
        [SerializeField] private AudioClip buttonClickSound;
        [SerializeField] private AudioClip countdownSound;

        [Header("Settings")]
        [SerializeField] private float masterVolume = 1f;
        [SerializeField] private float musicVolume = 0.5f;
        [SerializeField] private float sfxVolume = 0.8f;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            UpdateVolumes();
        }

        public void PlayDeathSound()
        {
            PlaySFX(deathSound);
        }

        public void PlayRuleChangeSound()
        {
            PlaySFX(ruleChangeSound);
        }

        public void PlayButtonClick()
        {
            PlaySFX(buttonClickSound);
        }

        public void PlayCountdown()
        {
            PlaySFX(countdownSound);
        }

        private void PlaySFX(AudioClip clip)
        {
            if (clip != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(clip);
            }
        }

        public void SetMasterVolume(float volume)
        {
            masterVolume = Mathf.Clamp01(volume);
            UpdateVolumes();
        }

        public void SetMusicVolume(float volume)
        {
            musicVolume = Mathf.Clamp01(volume);
            UpdateVolumes();
        }

        public void SetSFXVolume(float volume)
        {
            sfxVolume = Mathf.Clamp01(volume);
            UpdateVolumes();
        }

        private void UpdateVolumes()
        {
            if (musicSource != null)
                musicSource.volume = masterVolume * musicVolume;

            if (sfxSource != null)
                sfxSource.volume = masterVolume * sfxVolume;
        }

        public void PlayMusic(AudioClip music, bool loop = true)
        {
            if (musicSource != null && music != null)
            {
                musicSource.clip = music;
                musicSource.loop = loop;
                musicSource.Play();
            }
        }

        public void StopMusic()
        {
            if (musicSource != null)
                musicSource.Stop();
        }
    }
}
