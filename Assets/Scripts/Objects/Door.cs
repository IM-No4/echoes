using UnityEngine;
using System.Collections.Generic;
using EchoesOfTheGrid.Core;
using EchoesOfTheGrid.Audio;
using EchoesOfTheGrid.Visual;

namespace EchoesOfTheGrid.Objects
{
    /// <summary>
    /// A door that can be opened/closed based on pressure plate activation
    /// </summary>
    public class Door : MonoBehaviour, IGridObject
    {
        [Header("Audio")]
        [SerializeField] private string openSound = "DoorOpen";
        [SerializeField] private string closeSound = "DoorClose";
        
        [Header("Visual")]
        [SerializeField] private VisualFeedback visualFeedback;
        [Header("Door Settings")]
        [SerializeField] private bool startsOpen = false;
        [SerializeField] private float animationSpeed = 2f;
        
        [Header("References")]
        [SerializeField] private PressurePlate[] connectedPlates;
        
        private List<PressurePlate> runtimePlates = new List<PressurePlate>();
        private bool isOpen = false;
        private Vector2Int currentGridPosition;
        private Collider2D doorCollider;
        private SpriteRenderer spriteRenderer;
        
        private void Awake()
        {
            doorCollider = GetComponent<Collider2D>();
            spriteRenderer = GetComponent<SpriteRenderer>();
            isOpen = startsOpen;
            
            if (visualFeedback == null)
            {
                visualFeedback = GetComponent<VisualFeedback>();
            }
            
            UpdateDoorState();
        }
        
        private void Start()
        {
            if (GridSystem.Instance != null)
            {
                currentGridPosition = GridSystem.Instance.WorldToGrid(transform.position);
                if (!isOpen)
                {
                    GridSystem.Instance.RegisterObject(currentGridPosition, this);
                }
            }
            
            // Subscribe to pressure plate events
            foreach (var plate in connectedPlates)
            {
                if (plate != null)
                {
                    plate.OnActivationChanged += OnPlateActivationChanged;
                    runtimePlates.Add(plate);
                }
            }
        }
        
        private void OnDestroy()
        {
            foreach (var plate in connectedPlates)
            {
                if (plate != null)
                {
                    plate.OnActivationChanged -= OnPlateActivationChanged;
                }
            }
        }
        
        public void ConnectPlate(PressurePlate plate)
        {
            if (plate != null && !runtimePlates.Contains(plate))
            {
                runtimePlates.Add(plate);
                plate.OnActivationChanged += OnPlateActivationChanged;
                CheckPlates();
            }
        }
        
        public void ConnectPlates(PressurePlate[] plates)
        {
            foreach (var plate in plates)
            {
                ConnectPlate(plate);
            }
        }
        
        private void OnPlateActivationChanged(bool activated)
        {
            CheckPlates();
        }
        
        private void CheckPlates()
        {
            // Check if all required plates are activated
            bool allActivated = runtimePlates.Count > 0;
            foreach (var plate in runtimePlates)
            {
                if (plate != null && !plate.IsActivated())
                {
                    allActivated = false;
                    break;
                }
            }
            
            SetOpen(allActivated);
        }
        
        public void SetOpen(bool open)
        {
            if (isOpen != open)
            {
                isOpen = open;
                
                // Play sound
                if (SoundEffectManager.Instance != null)
                {
                    SoundEffectManager.Instance.PlaySound(open ? openSound : closeSound);
                }
                
                // Visual feedback
                if (visualFeedback != null)
                {
                    visualFeedback.FlashAndScale();
                }
                
                UpdateDoorState();
            }
        }
        
        private void UpdateDoorState()
        {
            if (doorCollider != null)
            {
                doorCollider.enabled = !isOpen;
            }
            
            if (spriteRenderer != null)
            {
                Color color = spriteRenderer.color;
                color.a = isOpen ? 0.3f : 1f;
                spriteRenderer.color = color;
            }
            
            if (GridSystem.Instance != null)
            {
                if (isOpen)
                {
                    GridSystem.Instance.UnregisterObject(currentGridPosition, this);
                }
                else
                {
                    GridSystem.Instance.RegisterObject(currentGridPosition, this);
                }
            }
        }
        
        // IGridObject implementation
        public Vector2Int GetGridPosition()
        {
            return currentGridPosition;
        }
        
        public bool IsSolid()
        {
            return !isOpen;
        }
        
        public bool CanBePushed()
        {
            return false;
        }
        
        public void OnPushed(Vector2Int direction)
        {
            // Doors cannot be pushed
        }
    }
}

