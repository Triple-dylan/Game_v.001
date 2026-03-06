using System;
using System.Collections.Generic;
using System.IO;
using BlackLedger.Data;
using UnityEngine;

namespace BlackLedger.Systems
{
    public sealed class SettingsService
    {
        public const int CurrentVersion = 1;

        private readonly string settingsPath;
        private readonly List<Vector2Int> resolutions = new();
        private SettingsDataV1 settings;

        public SettingsService(string filename = "black_ledger_settings.json")
        {
            settingsPath = Path.Combine(Application.persistentDataPath, filename);
        }

        public event Action SettingsChanged;

        public string SettingsPath => settingsPath;
        public SettingsDataV1 Current => settings?.Clone() ?? CreateDefault();
        public int ResolutionCount => resolutions.Count;

        public void Initialize()
        {
            BuildResolutionList();
            settings = LoadOrCreate();
            Sanitize();
            ApplyAll();
            SaveNow();
        }

        public string GetResolutionLabel(int index)
        {
            if (resolutions.Count == 0)
            {
                return "Auto";
            }

            int clamped = Mathf.Clamp(index, 0, resolutions.Count - 1);
            Vector2Int option = resolutions[clamped];
            return $"{option.x}x{option.y}";
        }

        public void SetMasterVolume(float value)
        {
            settings.masterVolume = Mathf.Clamp01(value);
            ApplyAudio();
            NotifyAndSave();
        }

        public void SetMusicVolume(float value)
        {
            settings.musicVolume = Mathf.Clamp01(value);
            NotifyAndSave();
        }

        public void SetSfxVolume(float value)
        {
            settings.sfxVolume = Mathf.Clamp01(value);
            NotifyAndSave();
        }

        public void SetFullscreen(bool value)
        {
            settings.fullscreen = value;
            ApplyDisplay();
            NotifyAndSave();
        }

        public void CycleResolution(int direction)
        {
            if (resolutions.Count == 0)
            {
                return;
            }

            int next = settings.resolutionIndex + Math.Sign(direction);
            if (next < 0)
            {
                next = resolutions.Count - 1;
            }
            else if (next >= resolutions.Count)
            {
                next = 0;
            }

            settings.resolutionIndex = next;
            ApplyDisplay();
            NotifyAndSave();
        }

        public void CycleQuality(int direction)
        {
            string[] levels = QualitySettings.names;
            if (levels == null || levels.Length == 0)
            {
                return;
            }

            int current = Mathf.Clamp(settings.qualityLevel, 0, levels.Length - 1);
            int next = current + Math.Sign(direction);
            if (next < 0)
            {
                next = levels.Length - 1;
            }
            else if (next >= levels.Length)
            {
                next = 0;
            }

            settings.qualityLevel = next;
            ApplyQuality();
            NotifyAndSave();
        }

        public void ResetToDefaults()
        {
            settings = CreateDefault();
            Sanitize();
            ApplyAll();
            NotifyAndSave();
        }

        private SettingsDataV1 LoadOrCreate()
        {
            if (!File.Exists(settingsPath))
            {
                SettingsDataV1 created = CreateDefault();
                settings = created;
                return created;
            }

            try
            {
                string json = File.ReadAllText(settingsPath);
                SettingsDataV1 parsed = JsonUtility.FromJson<SettingsDataV1>(json);
                return UpgradeToLatest(parsed);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"Settings load failed. Using defaults. Error: {ex.Message}");
                return CreateDefault();
            }
        }

        private SettingsDataV1 UpgradeToLatest(SettingsDataV1 source)
        {
            if (source == null)
            {
                return CreateDefault();
            }

            source.settingsVersion = CurrentVersion;
            return source;
        }

        private SettingsDataV1 CreateDefault()
        {
            return new SettingsDataV1
            {
                settingsVersion = CurrentVersion,
                masterVolume = 1f,
                musicVolume = 0.8f,
                sfxVolume = 0.9f,
                fullscreen = true,
                qualityLevel = QualitySettings.names != null && QualitySettings.names.Length > 0
                    ? Mathf.Clamp(QualitySettings.GetQualityLevel(), 0, QualitySettings.names.Length - 1)
                    : 0,
                resolutionIndex = ResolveCurrentResolutionIndex(),
            };
        }

        private void Sanitize()
        {
            settings ??= CreateDefault();
            settings.masterVolume = Mathf.Clamp01(settings.masterVolume);
            settings.musicVolume = Mathf.Clamp01(settings.musicVolume);
            settings.sfxVolume = Mathf.Clamp01(settings.sfxVolume);

            if (QualitySettings.names == null || QualitySettings.names.Length == 0)
            {
                settings.qualityLevel = 0;
            }
            else
            {
                settings.qualityLevel = Mathf.Clamp(settings.qualityLevel, 0, QualitySettings.names.Length - 1);
            }

            if (resolutions.Count == 0)
            {
                settings.resolutionIndex = 0;
            }
            else
            {
                settings.resolutionIndex = Mathf.Clamp(settings.resolutionIndex, 0, resolutions.Count - 1);
            }
        }

        private void ApplyAll()
        {
            ApplyAudio();
            ApplyQuality();
            ApplyDisplay();
        }

        private void ApplyAudio()
        {
            AudioListener.volume = settings.masterVolume;
        }

        private void ApplyQuality()
        {
            if (QualitySettings.names == null || QualitySettings.names.Length == 0)
            {
                return;
            }

            QualitySettings.SetQualityLevel(settings.qualityLevel, true);
        }

        private void ApplyDisplay()
        {
            if (resolutions.Count == 0)
            {
                return;
            }

            Vector2Int selected = resolutions[Mathf.Clamp(settings.resolutionIndex, 0, resolutions.Count - 1)];
            Screen.SetResolution(selected.x, selected.y, settings.fullscreen);
        }

        private void NotifyAndSave()
        {
            SettingsChanged?.Invoke();
            SaveNow();
        }

        private void SaveNow()
        {
            if (settings == null)
            {
                return;
            }

            settings.settingsVersion = CurrentVersion;
            string json = JsonUtility.ToJson(settings, true);
            File.WriteAllText(settingsPath, json);
        }

        private void BuildResolutionList()
        {
            resolutions.Clear();
            Resolution[] available = Screen.resolutions;

            if (available != null && available.Length > 0)
            {
                HashSet<string> seen = new();
                for (int i = 0; i < available.Length; i++)
                {
                    Resolution res = available[i];
                    string key = $"{res.width}x{res.height}";
                    if (seen.Add(key))
                    {
                        resolutions.Add(new Vector2Int(res.width, res.height));
                    }
                }

                resolutions.Sort((a, b) =>
                {
                    int areaCompare = (b.x * b.y).CompareTo(a.x * a.y);
                    return areaCompare != 0 ? areaCompare : b.x.CompareTo(a.x);
                });
            }

            if (resolutions.Count == 0)
            {
                resolutions.Add(new Vector2Int(1280, 720));
                resolutions.Add(new Vector2Int(1600, 900));
                resolutions.Add(new Vector2Int(1920, 1080));
            }
        }

        private int ResolveCurrentResolutionIndex()
        {
            if (resolutions.Count == 0)
            {
                return 0;
            }

            int currentWidth = Screen.width;
            int currentHeight = Screen.height;
            for (int i = 0; i < resolutions.Count; i++)
            {
                if (resolutions[i].x == currentWidth && resolutions[i].y == currentHeight)
                {
                    return i;
                }
            }

            return Mathf.Clamp(resolutions.Count - 1, 0, resolutions.Count - 1);
        }
    }
}
