using UnityEngine;

namespace Friendslop.Gameplay
{
    /// <summary>Flackernde Lichtquelle: Fernseher (bunt, unruhig), Neon (meist an, kurze Aussetzer), Kerze.</summary>
    public class LightFlicker : MonoBehaviour
    {
        public enum Style { Television, Neon, Candle }

        [SerializeField] Style style = Style.Neon;
        [SerializeField] Light targetLight;
        [SerializeField] Renderer targetRenderer;
        [SerializeField] Color emission = Color.white;

        float m_BaseIntensity;
        float m_Seed;
        MaterialPropertyBlock m_Mpb;
        Color m_TvColor = Color.white;
        float m_NextTv;

        void Awake()
        {
            if (targetLight == null) targetLight = GetComponent<Light>();
            if (targetLight != null) m_BaseIntensity = targetLight.intensity;
            m_Seed = Random.value * 100f;
        }

        void Update()
        {
            float k = 1f;
            Color tint = Color.white;
            switch (style)
            {
                case Style.Television:
                    if (Time.time >= m_NextTv)
                    {
                        m_NextTv = Time.time + Random.Range(0.08f, 0.6f);
                        m_TvColor = Color.HSVToRGB(Random.Range(0.5f, 0.7f), Random.Range(0.1f, 0.6f), 1f);
                    }
                    tint = m_TvColor;
                    k = 0.6f + 0.4f * Mathf.PerlinNoise(m_Seed, Time.time * 6f);
                    break;
                case Style.Neon:
                    float n = Mathf.PerlinNoise(m_Seed, Time.time * 3f);
                    k = n < 0.2f ? (Mathf.Sin(Time.time * 60f) > 0f ? 0.15f : 1f) : 1f;
                    break;
                case Style.Candle:
                    k = 0.8f + 0.2f * Mathf.PerlinNoise(m_Seed, Time.time * 8f);
                    break;
            }

            if (targetLight != null)
            {
                targetLight.intensity = m_BaseIntensity * k;
                if (style == Style.Television) targetLight.color = tint;
            }
            if (targetRenderer != null)
            {
                m_Mpb ??= new MaterialPropertyBlock();
                targetRenderer.GetPropertyBlock(m_Mpb);
                m_Mpb.SetColor("_EmissionColor", emission * tint * k);
                targetRenderer.SetPropertyBlock(m_Mpb);
            }
        }
    }
}
