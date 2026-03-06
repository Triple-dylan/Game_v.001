using BlackLedger.Data;
using UnityEngine;

namespace BlackLedger.Systems
{
    public sealed class ThemeRuntimeController : MonoBehaviour
    {
        [SerializeField] private ThemeProfileSO[] profiles;
        [SerializeField] private Light directionalLight;
        [SerializeField] private Renderer[] tintedRenderers;
        [SerializeField] private bool allowDebugCycle = true;
        [SerializeField] private int startingProfileIndex;

        private int currentIndex;

        private void Start()
        {
            currentIndex = Mathf.Clamp(startingProfileIndex, 0, Mathf.Max(0, profiles.Length - 1));
            ApplyCurrent();
        }

        private void Update()
        {
            if (!allowDebugCycle)
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.F2))
            {
                SetProfile(0);
            }
            else if (Input.GetKeyDown(KeyCode.F3))
            {
                SetProfile(1);
            }
            else if (Input.GetKeyDown(KeyCode.F4))
            {
                SetProfile(2);
            }
        }

        public void SetProfile(int index)
        {
            if (profiles == null || profiles.Length == 0)
            {
                return;
            }

            currentIndex = Mathf.Clamp(index, 0, profiles.Length - 1);
            ApplyCurrent();
        }

        private void ApplyCurrent()
        {
            if (profiles == null || profiles.Length == 0)
            {
                return;
            }

            ThemeProfileSO profile = profiles[Mathf.Clamp(currentIndex, 0, profiles.Length - 1)];
            if (profile == null)
            {
                return;
            }

            RenderSettings.ambientLight = profile.AmbientLight;

            if (directionalLight != null)
            {
                directionalLight.color = profile.DirectionalLightColor;
                directionalLight.intensity = profile.DirectionalLightIntensity;
            }

            for (int i = 0; i < tintedRenderers.Length; i++)
            {
                Renderer rendererTarget = tintedRenderers[i];
                if (rendererTarget == null)
                {
                    continue;
                }

                Material material = rendererTarget.material;
                if (material == null)
                {
                    continue;
                }

                if (material.HasProperty("_BaseColor"))
                {
                    material.SetColor("_BaseColor", profile.EnvironmentTint);
                }
                else if (material.HasProperty("_Color"))
                {
                    material.SetColor("_Color", profile.EnvironmentTint);
                }
            }
        }
    }
}
