using System;

namespace BlackLedger.Data
{
    [Serializable]
    public sealed class SettingsDataV1
    {
        public int settingsVersion = 1;
        public float masterVolume = 1f;
        public float musicVolume = 0.8f;
        public float sfxVolume = 0.9f;
        public bool fullscreen = true;
        public int qualityLevel = -1;
        public int resolutionIndex;

        public SettingsDataV1 Clone()
        {
            return new SettingsDataV1
            {
                settingsVersion = settingsVersion,
                masterVolume = masterVolume,
                musicVolume = musicVolume,
                sfxVolume = sfxVolume,
                fullscreen = fullscreen,
                qualityLevel = qualityLevel,
                resolutionIndex = resolutionIndex,
            };
        }
    }
}
