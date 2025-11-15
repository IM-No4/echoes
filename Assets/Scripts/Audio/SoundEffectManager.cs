using UnityEngine;
using System.Collections.Generic;

namespace EchoesOfTheGrid.Audio
{
    /// <summary>
    /// Manages sound effects for the game
    /// </summary>
    public class SoundEffectManager : MonoBehaviour
    {
        [System.Serializable]
        public class SoundEffect
        {
            public string name;
            public AudioClip clip;
            [Range(0f, 1f)]
            public float volume = 1f;
            [Range(0.1f, 3f)]
            public float pitch = 1f;
        }
        
        [Header("Audio Settings")]
        [SerializeField] private AudioSource audioSourcePrefab;
        [SerializeField] private int audioSourcePoolSize = 10;
        [Range(0f, 1f)]
        [SerializeField] private float masterVolume = 1f;
        
        [Header("Sound Effects")]
        [SerializeField] private List<SoundEffect> soundEffects = new List<SoundEffect>();
        
        private Queue<AudioSource> audioSourcePool = new Queue<AudioSource>();
        private Dictionary<string, SoundEffect> soundEffectDict = new Dictionary<string, SoundEffect>();
        
        public static SoundEffectManager Instance { get; private set; }
        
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
            // Create audio source pool
            if (audioSourcePrefab == null)
            {
                GameObject sourceObj = new GameObject("AudioSource");
                audioSourcePrefab = sourceObj.AddComponent<AudioSource>();
                audioSourcePrefab.playOnAwake = false;
            }
            
            for (int i = 0; i < audioSourcePoolSize; i++)
            {
                AudioSource source = Instantiate(audioSourcePrefab, transform);
                source.gameObject.SetActive(false);
                audioSourcePool.Enqueue(source);
            }
            
            // Build dictionary
            foreach (var sfx in soundEffects)
            {
                if (!string.IsNullOrEmpty(sfx.name) && sfx.clip != null)
                {
                    soundEffectDict[sfx.name] = sfx;
                }
            }
        }
        
        public void PlaySound(string soundName)
        {
            if (!soundEffectDict.ContainsKey(soundName))
            {
                Debug.LogWarning($"Sound effect '{soundName}' not found!");
                return;
            }
            
            SoundEffect sfx = soundEffectDict[soundName];
            PlaySound(sfx);
        }
        
        public void PlaySound(SoundEffect sfx)
        {
            if (sfx == null || sfx.clip == null)
                return;
            
            AudioSource source = GetAudioSource();
            if (source != null)
            {
                source.clip = sfx.clip;
                source.volume = sfx.volume * masterVolume;
                source.pitch = sfx.pitch;
                source.Play();
                
                StartCoroutine(ReturnAudioSource(source, sfx.clip.length));
            }
        }
        
        private AudioSource GetAudioSource()
        {
            if (audioSourcePool.Count > 0)
            {
                AudioSource source = audioSourcePool.Dequeue();
                source.gameObject.SetActive(true);
                return source;
            }
            
            // Create new one if pool is empty
            AudioSource newSource = Instantiate(audioSourcePrefab, transform);
            return newSource;
        }
        
        private System.Collections.IEnumerator ReturnAudioSource(AudioSource source, float delay)
        {
            yield return new WaitForSeconds(delay);
            source.gameObject.SetActive(false);
            audioSourcePool.Enqueue(source);
        }
        
        public void SetMasterVolume(float volume)
        {
            masterVolume = Mathf.Clamp01(volume);
        }
        
        public float GetMasterVolume()
        {
            return masterVolume;
        }
    }
}

