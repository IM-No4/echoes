using UnityEngine;
using System.Collections.Generic;

namespace EchoesOfTheGrid.Visual
{
    /// <summary>
    /// Manages particle effects for the game
    /// </summary>
    public class ParticleEffectManager : MonoBehaviour
    {
        [System.Serializable]
        public class ParticleEffect
        {
            public string name;
            public GameObject prefab;
            public float duration = 2f;
        }
        
        [Header("Particle Effects")]
        [SerializeField] private List<ParticleEffect> particleEffects = new List<ParticleEffect>();
        
        [Header("Pool Settings")]
        [SerializeField] private int poolSize = 20;
        
        private Dictionary<string, ParticleEffect> effectDict = new Dictionary<string, ParticleEffect>();
        private Dictionary<string, Queue<GameObject>> effectPools = new Dictionary<string, Queue<GameObject>>();
        
        public static ParticleEffectManager Instance { get; private set; }
        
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
            foreach (var effect in particleEffects)
            {
                if (!string.IsNullOrEmpty(effect.name) && effect.prefab != null)
                {
                    effectDict[effect.name] = effect;
                    
                    // Create pool for this effect
                    Queue<GameObject> pool = new Queue<GameObject>();
                    for (int i = 0; i < poolSize; i++)
                    {
                        GameObject obj = Instantiate(effect.prefab, transform);
                        obj.SetActive(false);
                        pool.Enqueue(obj);
                    }
                    effectPools[effect.name] = pool;
                }
            }
        }
        
        public void PlayEffect(string effectName, Vector3 position, Quaternion rotation = default)
        {
            if (!effectDict.ContainsKey(effectName))
            {
                Debug.LogWarning($"Particle effect '{effectName}' not found!");
                return;
            }
            
            ParticleEffect effect = effectDict[effectName];
            PlayEffect(effect, position, rotation);
        }
        
        public void PlayEffect(ParticleEffect effect, Vector3 position, Quaternion rotation = default)
        {
            if (effect == null || effect.prefab == null)
                return;
            
            GameObject effectObj = GetEffectFromPool(effect.name);
            if (effectObj != null)
            {
                effectObj.transform.position = position;
                if (rotation != default)
                {
                    effectObj.transform.rotation = rotation;
                }
                effectObj.SetActive(true);
                
                // Return to pool after duration
                StartCoroutine(ReturnEffectToPool(effectObj, effect.name, effect.duration));
            }
        }
        
        private GameObject GetEffectFromPool(string effectName)
        {
            if (effectPools.ContainsKey(effectName) && effectPools[effectName].Count > 0)
            {
                return effectPools[effectName].Dequeue();
            }
            
            // Create new if pool is empty
            if (effectDict.ContainsKey(effectName))
            {
                return Instantiate(effectDict[effectName].prefab, transform);
            }
            
            return null;
        }
        
        private System.Collections.IEnumerator ReturnEffectToPool(GameObject effectObj, string effectName, float delay)
        {
            yield return new WaitForSeconds(delay);
            
            if (effectObj != null)
            {
                effectObj.SetActive(false);
                if (effectPools.ContainsKey(effectName))
                {
                    effectPools[effectName].Enqueue(effectObj);
                }
            }
        }
    }
}

