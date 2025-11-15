using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace EchoesOfTheGrid.Audio
{
    /// <summary>
    /// Manages background music for the game
    /// </summary>
    public class MusicManager : MonoBehaviour
    {
        [System.Serializable]
        public class MusicTrack
        {
            public string name;
            public AudioClip clip;
            [Range(0f, 1f)]
            public float volume = 0.7f;
            public bool loop = true;
        }
        
        [Header("Music Settings")]
        [SerializeField] private List<MusicTrack> musicTracks = new List<MusicTrack>();
        [Range(0f, 1f)]
        [SerializeField] private float masterVolume = 0.7f;
        [SerializeField] private float fadeDuration = 1f;
        
        [Header("Audio Source")]
        [SerializeField] private AudioSource musicSource;
        
        private MusicTrack currentTrack;
        private Coroutine fadeCoroutine;
        
        public static MusicManager Instance { get; private set; }
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                Initialize();
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        private void Initialize()
        {
            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
                musicSource.playOnAwake = false;
                musicSource.loop = true;
            }
        }
        
        public void PlayMusic(string trackName, bool fadeIn = true)
        {
            MusicTrack track = musicTracks.Find(t => t.name == trackName);
            if (track != null)
            {
                PlayMusic(track, fadeIn);
            }
            else
            {
                Debug.LogWarning($"Music track '{trackName}' not found!");
            }
        }
        
        public void PlayMusic(MusicTrack track, bool fadeIn = true)
        {
            if (track == null || track.clip == null)
                return;
            
            if (fadeCoroutine != null)
            {
                StopCoroutine(fadeCoroutine);
            }
            
            currentTrack = track;
            
            if (fadeIn && musicSource.isPlaying)
            {
                fadeCoroutine = StartCoroutine(FadeToNewTrack(track));
            }
            else
            {
                musicSource.clip = track.clip;
                musicSource.volume = track.volume * masterVolume;
                musicSource.loop = track.loop;
                musicSource.Play();
            }
        }
        
        public void StopMusic(bool fadeOut = true)
        {
            if (fadeOut && musicSource.isPlaying)
            {
                if (fadeCoroutine != null)
                {
                    StopCoroutine(fadeCoroutine);
                }
                fadeCoroutine = StartCoroutine(FadeOut());
            }
            else
            {
                musicSource.Stop();
            }
        }
        
        private IEnumerator FadeToNewTrack(MusicTrack newTrack)
        {
            // Fade out current track
            float startVolume = musicSource.volume;
            float elapsed = 0f;
            
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                musicSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / fadeDuration);
                yield return null;
            }
            
            // Switch track
            musicSource.clip = newTrack.clip;
            musicSource.loop = newTrack.loop;
            musicSource.Play();
            
            // Fade in new track
            elapsed = 0f;
            float targetVolume = newTrack.volume * masterVolume;
            
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                musicSource.volume = Mathf.Lerp(0f, targetVolume, elapsed / fadeDuration);
                yield return null;
            }
            
            musicSource.volume = targetVolume;
            fadeCoroutine = null;
        }
        
        private IEnumerator FadeOut()
        {
            float startVolume = musicSource.volume;
            float elapsed = 0f;
            
            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                musicSource.volume = Mathf.Lerp(startVolume, 0f, elapsed / fadeDuration);
                yield return null;
            }
            
            musicSource.Stop();
            musicSource.volume = startVolume;
            fadeCoroutine = null;
        }
        
        public void SetMasterVolume(float volume)
        {
            masterVolume = Mathf.Clamp01(volume);
            if (musicSource != null && currentTrack != null)
            {
                musicSource.volume = currentTrack.volume * masterVolume;
            }
        }
        
        public float GetMasterVolume()
        {
            return masterVolume;
        }
    }
}

