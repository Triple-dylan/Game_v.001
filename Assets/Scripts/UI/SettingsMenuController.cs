using BlackLedger.Systems;
using UnityEngine;
using UnityEngine.UI;

namespace BlackLedger.UI
{
    public sealed class SettingsMenuController : MonoBehaviour
    {
        [SerializeField] private CanvasGroup root;
        [SerializeField] private Text masterVolumeValue;
        [SerializeField] private Text musicVolumeValue;
        [SerializeField] private Text sfxVolumeValue;
        [SerializeField] private Text qualityValue;
        [SerializeField] private Text resolutionValue;
        [SerializeField] private Text fullscreenValue;
        [SerializeField] private bool hideOnAwake = true;
        [SerializeField] private float volumeStep = 0.1f;

        private bool subscribed;

        public bool IsVisible => root != null && root.gameObject.activeSelf && root.alpha > 0.01f;

        public void Configure(
            CanvasGroup canvasGroup,
            Text master,
            Text music,
            Text sfx,
            Text quality,
            Text resolution,
            Text fullscreen)
        {
            root = canvasGroup;
            masterVolumeValue = master;
            musicVolumeValue = music;
            sfxVolumeValue = sfx;
            qualityValue = quality;
            resolutionValue = resolution;
            fullscreenValue = fullscreen;
        }

        private void Awake()
        {
            if (hideOnAwake)
            {
                SetVisible(false);
            }
        }

        private void OnEnable()
        {
            TrySubscribe();
            RefreshView();
        }

        private void OnDisable()
        {
            if (subscribed && GameBootstrap.Services != null)
            {
                GameBootstrap.Services.Settings.SettingsChanged -= HandleSettingsChanged;
            }

            subscribed = false;
        }

        public void Open()
        {
            SetVisible(true);
            RefreshView();
        }

        public void Close()
        {
            SetVisible(false);
        }

        public void Toggle()
        {
            SetVisible(!IsVisible);
            if (IsVisible)
            {
                RefreshView();
            }
        }

        public void IncreaseMasterVolume()
        {
            if (TryGetSettings(out SettingsService settings))
            {
                settings.SetMasterVolume(settings.Current.masterVolume + volumeStep);
            }
        }

        public void DecreaseMasterVolume()
        {
            if (TryGetSettings(out SettingsService settings))
            {
                settings.SetMasterVolume(settings.Current.masterVolume - volumeStep);
            }
        }

        public void IncreaseMusicVolume()
        {
            if (TryGetSettings(out SettingsService settings))
            {
                settings.SetMusicVolume(settings.Current.musicVolume + volumeStep);
            }
        }

        public void DecreaseMusicVolume()
        {
            if (TryGetSettings(out SettingsService settings))
            {
                settings.SetMusicVolume(settings.Current.musicVolume - volumeStep);
            }
        }

        public void IncreaseSfxVolume()
        {
            if (TryGetSettings(out SettingsService settings))
            {
                settings.SetSfxVolume(settings.Current.sfxVolume + volumeStep);
            }
        }

        public void DecreaseSfxVolume()
        {
            if (TryGetSettings(out SettingsService settings))
            {
                settings.SetSfxVolume(settings.Current.sfxVolume - volumeStep);
            }
        }

        public void NextQuality()
        {
            if (TryGetSettings(out SettingsService settings))
            {
                settings.CycleQuality(1);
            }
        }

        public void PreviousQuality()
        {
            if (TryGetSettings(out SettingsService settings))
            {
                settings.CycleQuality(-1);
            }
        }

        public void NextResolution()
        {
            if (TryGetSettings(out SettingsService settings))
            {
                settings.CycleResolution(1);
            }
        }

        public void PreviousResolution()
        {
            if (TryGetSettings(out SettingsService settings))
            {
                settings.CycleResolution(-1);
            }
        }

        public void ToggleFullscreen()
        {
            if (TryGetSettings(out SettingsService settings))
            {
                settings.SetFullscreen(!settings.Current.fullscreen);
            }
        }

        public void ResetDefaults()
        {
            if (TryGetSettings(out SettingsService settings))
            {
                settings.ResetToDefaults();
            }
        }

        private void HandleSettingsChanged()
        {
            RefreshView();
        }

        private void TrySubscribe()
        {
            if (subscribed || GameBootstrap.Services == null)
            {
                return;
            }

            GameBootstrap.Services.Settings.SettingsChanged += HandleSettingsChanged;
            subscribed = true;
        }

        private bool TryGetSettings(out SettingsService settings)
        {
            settings = GameBootstrap.Services?.Settings;
            return settings != null;
        }

        private void RefreshView()
        {
            if (!TryGetSettings(out SettingsService settings))
            {
                return;
            }

            var data = settings.Current;
            if (masterVolumeValue != null)
            {
                masterVolumeValue.text = ToPercent(data.masterVolume);
            }

            if (musicVolumeValue != null)
            {
                musicVolumeValue.text = ToPercent(data.musicVolume);
            }

            if (sfxVolumeValue != null)
            {
                sfxVolumeValue.text = ToPercent(data.sfxVolume);
            }

            if (qualityValue != null)
            {
                string[] qualities = QualitySettings.names;
                qualityValue.text = qualities != null && qualities.Length > 0
                    ? qualities[Mathf.Clamp(data.qualityLevel, 0, qualities.Length - 1)]
                    : "N/A";
            }

            if (resolutionValue != null)
            {
                resolutionValue.text = settings.GetResolutionLabel(data.resolutionIndex);
            }

            if (fullscreenValue != null)
            {
                fullscreenValue.text = data.fullscreen ? "On" : "Off";
            }
        }

        private void SetVisible(bool visible)
        {
            if (root == null)
            {
                return;
            }

            root.gameObject.SetActive(visible);
            root.alpha = visible ? 1f : 0f;
            root.interactable = visible;
            root.blocksRaycasts = visible;
        }

        private static string ToPercent(float value)
        {
            return $"{Mathf.RoundToInt(Mathf.Clamp01(value) * 100f)}%";
        }
    }
}
