
using UnityEngine;

namespace Inscribe.Core
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class NeonAppearance : MonoBehaviour
    {
        [Header("Neon Appearance")]
        [SerializeField, ColorUsage(true, true)]
        private Color glowColor = Color.cyan;

        [SerializeField, Min(0f)]
        //private float intensity = 2f;

        private SpriteRenderer spriteRenderer;
        private MaterialPropertyBlock propertyBlock;

        private static readonly int GlowColorID =
            Shader.PropertyToID("_GlowColor");

        private static readonly int IntensityID =
            Shader.PropertyToID("_Intensity");

        private void Awake()
        {
            Initialize();
            ApplyAppearance();
        }

        private void Initialize()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            propertyBlock = new MaterialPropertyBlock();
        }

        private void ApplyAppearance()
        {
            spriteRenderer.GetPropertyBlock(propertyBlock);

            propertyBlock.SetColor(GlowColorID, glowColor);
            //propertyBlock.SetFloat(IntensityID, intensity);

            spriteRenderer.SetPropertyBlock(propertyBlock);
        }

        private void OnValidate()
        {
            if (spriteRenderer == null)
                spriteRenderer = GetComponent<SpriteRenderer>();

            if (spriteRenderer == null)
                return;

            propertyBlock ??= new MaterialPropertyBlock();

            ApplyAppearance();
        }
    }
}
