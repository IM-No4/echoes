using UnityEngine;
using System.Collections;

namespace EchoesOfTheGrid.Visual
{
    /// <summary>
    /// Provides visual feedback for game events (flashing, scaling, etc.)
    /// </summary>
    public class VisualFeedback : MonoBehaviour
    {
        [Header("Flash Settings")]
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Color flashColor = Color.white;
        [SerializeField] private float flashDuration = 0.2f;
        
        [Header("Scale Settings")]
        [SerializeField] private bool useScaleFeedback = true;
        [SerializeField] private float scaleAmount = 1.2f;
        [SerializeField] private float scaleDuration = 0.2f;
        
        private Color originalColor;
        private Vector3 originalScale;
        private Coroutine flashCoroutine;
        private Coroutine scaleCoroutine;
        
        private void Awake()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }
            
            if (spriteRenderer != null)
            {
                originalColor = spriteRenderer.color;
            }
            
            originalScale = transform.localScale;
        }
        
        public void Flash()
        {
            if (spriteRenderer == null)
                return;
            
            if (flashCoroutine != null)
            {
                StopCoroutine(flashCoroutine);
            }
            
            flashCoroutine = StartCoroutine(FlashCoroutine());
        }
        
        public void ScalePulse()
        {
            if (!useScaleFeedback)
                return;
            
            if (scaleCoroutine != null)
            {
                StopCoroutine(scaleCoroutine);
            }
            
            scaleCoroutine = StartCoroutine(ScalePulseCoroutine());
        }
        
        public void FlashAndScale()
        {
            Flash();
            ScalePulse();
        }
        
        private IEnumerator FlashCoroutine()
        {
            if (spriteRenderer == null)
                yield break;
            
            spriteRenderer.color = flashColor;
            yield return new WaitForSeconds(flashDuration);
            spriteRenderer.color = originalColor;
            flashCoroutine = null;
        }
        
        private IEnumerator ScalePulseCoroutine()
        {
            Vector3 targetScale = originalScale * scaleAmount;
            float elapsed = 0f;
            
            // Scale up
            while (elapsed < scaleDuration / 2f)
            {
                elapsed += Time.deltaTime;
                transform.localScale = Vector3.Lerp(originalScale, targetScale, elapsed / (scaleDuration / 2f));
                yield return null;
            }
            
            // Scale down
            elapsed = 0f;
            while (elapsed < scaleDuration / 2f)
            {
                elapsed += Time.deltaTime;
                transform.localScale = Vector3.Lerp(targetScale, originalScale, elapsed / (scaleDuration / 2f));
                yield return null;
            }
            
            transform.localScale = originalScale;
            scaleCoroutine = null;
        }
    }
}

