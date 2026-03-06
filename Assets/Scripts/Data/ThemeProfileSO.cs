using UnityEngine;

namespace BlackLedger.Data
{
    [CreateAssetMenu(menuName = "Black Ledger/Theme/Theme Profile", fileName = "ThemeProfile_")]
    public sealed class ThemeProfileSO : ScriptableObject
    {
        [SerializeField] private string profileId = "theme.profile";
        [SerializeField] private string displayName = "Theme";
        [SerializeField] private Color ambientLight = new(0.1f, 0.1f, 0.1f, 1f);
        [SerializeField] private Color directionalLightColor = new(0.9f, 0.9f, 0.9f, 1f);
        [SerializeField] private float directionalLightIntensity = 1f;
        [SerializeField] private Color environmentTint = new(0.2f, 0.2f, 0.2f, 1f);
        [SerializeField] private Color uiAccent = new(0.8f, 0.8f, 0.8f, 1f);

        public string ProfileId => profileId;
        public string DisplayName => displayName;
        public Color AmbientLight => ambientLight;
        public Color DirectionalLightColor => directionalLightColor;
        public float DirectionalLightIntensity => directionalLightIntensity;
        public Color EnvironmentTint => environmentTint;
        public Color UiAccent => uiAccent;
    }
}
