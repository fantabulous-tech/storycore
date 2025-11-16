using UnityEngine;
using System.Collections;

namespace StoryCore.VR
{
    /// <summary>
    /// Replaces VRTK_HeadsetFade - screen fade utility
    /// Provides backward compatibility with VRTK fade patterns
    /// </summary>
    public class VRHeadsetFade : MonoBehaviour
    {
        private static VRHeadsetFade instance;
        private Material fadeMaterial;
        private float currentAlpha = 0f;
        private Color currentColor = Color.black;

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Debug.LogWarning("Multiple VRHeadsetFade instances detected. Destroying duplicate.");
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            CreateFadeMaterial();
        }

        private void CreateFadeMaterial()
        {
            // Create fade material with unlit shader
            Shader unlitColorShader = Shader.Find("Unlit/Color");
            if (unlitColorShader == null)
            {
                Debug.LogError("VRHeadsetFade: Could not find Unlit/Color shader");
                unlitColorShader = Shader.Find("Standard");
            }

            fadeMaterial = new Material(unlitColorShader);
            fadeMaterial.color = new Color(0, 0, 0, 0);
        }

        /// <summary>
        /// Fade the headset view to a color over a duration
        /// Replaces: VRTK_HeadsetFade.Fade(color, duration)
        /// </summary>
        public static void Fade(Color color, float duration)
        {
            if (instance != null)
            {
                instance.StartCoroutine(instance.FadeCoroutine(color, duration));
            }
            else
            {
                Debug.LogWarning("VRHeadsetFade: No instance available. Add VRHeadsetFade component to scene.");
            }
        }

        /// <summary>
        /// Immediately set fade to a color (no transition)
        /// </summary>
        public static void FadeImmediate(Color color)
        {
            if (instance != null)
            {
                instance.currentAlpha = color.a;
                instance.currentColor = color;
                instance.fadeMaterial.color = color;
            }
        }

        /// <summary>
        /// Check if currently faded
        /// </summary>
        public static bool IsFaded()
        {
            return instance != null && instance.currentAlpha > 0f;
        }

        private IEnumerator FadeCoroutine(Color targetColor, float duration)
        {
            Color startColor = new Color(currentColor.r, currentColor.g, currentColor.b, currentAlpha);
            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = duration > 0 ? Mathf.Clamp01(elapsed / duration) : 1f;

                currentColor = Color.Lerp(startColor, targetColor, t);
                currentAlpha = currentColor.a;
                fadeMaterial.color = currentColor;

                yield return null;
            }

            currentColor = targetColor;
            currentAlpha = targetColor.a;
            fadeMaterial.color = targetColor;
        }

        private void OnRenderImage(RenderTexture source, RenderTexture destination)
        {
            // Apply fade effect if alpha > 0
            if (currentAlpha > 0f && fadeMaterial != null)
            {
                // Draw full-screen quad with fade color
                Graphics.Blit(source, destination);

                GL.PushMatrix();
                GL.LoadOrtho();

                fadeMaterial.SetPass(0);

                GL.Begin(GL.QUADS);
                GL.Color(fadeMaterial.color);
                GL.Vertex3(0, 0, 0);
                GL.Vertex3(1, 0, 0);
                GL.Vertex3(1, 1, 0);
                GL.Vertex3(0, 1, 0);
                GL.End();

                GL.PopMatrix();
            }
            else
            {
                Graphics.Blit(source, destination);
            }
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }

            if (fadeMaterial != null)
            {
                Destroy(fadeMaterial);
            }
        }
    }
}
