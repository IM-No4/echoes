using UnityEngine;
using System.Collections.Generic;
using EchoesOfTheGrid.Core;
using EchoesOfTheGrid.Audio;
using EchoesOfTheGrid.Visual;

namespace EchoesOfTheGrid.Objects
{
    /// <summary>
    /// A pressure plate that activates when something stands on it
    /// </summary>
    public class PressurePlate : MonoBehaviour
    {
        [Header("Audio")]
        [SerializeField] private string activateSound = "PlateActivate";
        [SerializeField] private string deactivateSound = "PlateDeactivate";
        
        [Header("Visual")]
        [SerializeField] private VisualFeedback visualFeedback;
        [Header("Pressure Plate Settings")]
        [SerializeField] private bool requiresPlayer = false;
        [SerializeField] private bool requiresBlock = false;
        [SerializeField] private bool acceptsEcho = true;
        
        [Header("Visual Settings")]
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Color activeColor = Color.green;
        [SerializeField] private Color inactiveColor = Color.red;
        
        private bool isActivated = false;
        private HashSet<IGridObject> objectsOnPlate = new HashSet<IGridObject>();
        
        public System.Action<bool> OnActivationChanged;
        
        private void Start()
        {
            if (spriteRenderer != null)
            {
                spriteRenderer.color = inactiveColor;
            }
            
            if (visualFeedback == null)
            {
                visualFeedback = GetComponent<VisualFeedback>();
            }
        }
        
        private void OnTriggerEnter2D(Collider2D other)
        {
            IGridObject gridObj = other.GetComponent<IGridObject>();
            if (gridObj != null)
            {
                CheckObject(gridObj, true);
            }
        }
        
        private void OnTriggerExit2D(Collider2D other)
        {
            IGridObject gridObj = other.GetComponent<IGridObject>();
            if (gridObj != null)
            {
                CheckObject(gridObj, false);
            }
        }
        
        private void CheckObject(IGridObject obj, bool entering)
        {
            if (entering)
            {
                objectsOnPlate.Add(obj);
            }
            else
            {
                objectsOnPlate.Remove(obj);
            }
            
            UpdateActivation();
        }
        
        private void UpdateActivation()
        {
            bool shouldBeActive = false;
            
            if (objectsOnPlate.Count == 0)
            {
                shouldBeActive = false;
            }
            else
            {
                bool hasPlayer = false;
                bool hasBlock = false;
                bool hasEcho = false;
                
                foreach (var obj in objectsOnPlate)
                {
                    if (obj is Player.PlayerController)
                        hasPlayer = true;
                    else if (obj is Objects.PushableBlock)
                        hasBlock = true;
                    else if (obj is Echo.EchoController)
                        hasEcho = true;
                }
                
                shouldBeActive = (!requiresPlayer || hasPlayer) &&
                                (!requiresBlock || hasBlock) &&
                                (acceptsEcho || !hasEcho);
            }
            
            if (shouldBeActive != isActivated)
            {
                isActivated = shouldBeActive;
                
                if (spriteRenderer != null)
                {
                    spriteRenderer.color = isActivated ? activeColor : inactiveColor;
                }
                
                // Play sound
                if (SoundEffectManager.Instance != null)
                {
                    SoundEffectManager.Instance.PlaySound(isActivated ? activateSound : deactivateSound);
                }
                
                // Visual feedback
                if (visualFeedback != null)
                {
                    visualFeedback.FlashAndScale();
                }
                
                OnActivationChanged?.Invoke(isActivated);
            }
        }
        
        public bool IsActivated()
        {
            return isActivated;
        }
    }
}

