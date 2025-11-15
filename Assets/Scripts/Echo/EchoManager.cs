using UnityEngine;
using System.Collections.Generic;
using EchoesOfTheGrid.Core;
using EchoesOfTheGrid.Visual;
using EchoesOfTheGrid.Audio;

namespace EchoesOfTheGrid.Echo
{
    /// <summary>
    /// Manages all echo instances in the game
    /// </summary>
    public class EchoManager : MonoBehaviour
    {
        [Header("Echo Settings")]
        [SerializeField] private GameObject echoPrefab;
        [SerializeField] private Transform echoContainer;
        
        [Header("Effects")]
        [SerializeField] private string echoSpawnParticleEffect = "EchoSpawn";
        [SerializeField] private string echoSpawnSound = "EchoSpawn";
        
        private List<EchoController> activeEchoes = new List<EchoController>();
        
        public static EchoManager Instance { get; private set; }
        
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
            
            if (echoContainer == null)
            {
                echoContainer = new GameObject("EchoContainer").transform;
                echoContainer.SetParent(transform);
            }
        }
        
        public void SpawnEcho(List<MoveRecord> moves, Vector2Int startPosition)
        {
            if (echoPrefab == null)
            {
                Debug.LogWarning("Echo prefab not assigned!");
                return;
            }
            
            Vector3 spawnPosition = GridSystem.Instance.GridToWorld(startPosition);
            
            // Play particle effect
            if (ParticleEffectManager.Instance != null)
            {
                ParticleEffectManager.Instance.PlayEffect(echoSpawnParticleEffect, spawnPosition);
            }
            
            // Play sound effect
            if (SoundEffectManager.Instance != null)
            {
                SoundEffectManager.Instance.PlaySound(echoSpawnSound);
            }
            
            GameObject echoObj = Instantiate(echoPrefab, spawnPosition, Quaternion.identity, echoContainer);
            EchoController echo = echoObj.GetComponent<EchoController>();
            
            if (echo == null)
            {
                echo = echoObj.AddComponent<EchoController>();
            }
            
            echo.Initialize(moves, startPosition);
            echo.OnEchoDestroyed += OnEchoDestroyed;
            
            activeEchoes.Add(echo);
        }
        
        public void FreezeAllEchoes()
        {
            foreach (var echo in activeEchoes)
            {
                echo.Freeze();
            }
        }
        
        public void UnfreezeAllEchoes()
        {
            foreach (var echo in activeEchoes)
            {
                echo.Unfreeze();
            }
        }
        
        public void DestroyAllEchoes()
        {
            for (int i = activeEchoes.Count - 1; i >= 0; i--)
            {
                if (activeEchoes[i] != null)
                {
                    activeEchoes[i].DestroyEcho();
                }
            }
            activeEchoes.Clear();
        }
        
        private void OnEchoDestroyed(EchoController echo)
        {
            activeEchoes.Remove(echo);
        }
        
        public int GetActiveEchoCount()
        {
            return activeEchoes.Count;
        }
    }
}

