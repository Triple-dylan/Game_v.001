using System.Text;
using BlackLedger.Combat;
using BlackLedger.Systems;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlackLedger.UI
{
    public sealed class DevDebugOverlay : MonoBehaviour
    {
        [SerializeField] private KeyCode primaryToggleKey = KeyCode.BackQuote;
        [SerializeField] private KeyCode secondaryToggleKey = KeyCode.F1;
        [SerializeField] private bool visibleByDefault = true;

        private bool isVisible;
        private CombatSessionController cachedCombat;
        private float nextCombatLookupTime;
        private Vector2 scroll;

        private GUIStyle headerStyle;
        private GUIStyle bodyStyle;

        private void Awake()
        {
            isVisible = visibleByDefault;
            SetupStyles();
        }

        private void Update()
        {
            if (Input.GetKeyDown(primaryToggleKey) || Input.GetKeyDown(secondaryToggleKey))
            {
                isVisible = !isVisible;
            }

            if (Time.unscaledTime >= nextCombatLookupTime)
            {
                cachedCombat = FindFirstObjectByType<CombatSessionController>();
                nextCombatLookupTime = Time.unscaledTime + 0.4f;
            }
        }

        private void OnGUI()
        {
            if (!isVisible)
            {
                return;
            }

            Rect panelRect = new(10f, 10f, 430f, 360f);
            GUILayout.BeginArea(panelRect, GUI.skin.box);

            GUILayout.Label("Black Ledger Debug Overlay", headerStyle);
            GUILayout.Label($"Toggle: {primaryToggleKey} or {secondaryToggleKey}", bodyStyle);
            GUILayout.Space(6f);

            GameServices services = GameBootstrap.Services;
            if (services == null)
            {
                GUILayout.Label("Services are not initialized yet.", bodyStyle);
                GUILayout.EndArea();
                return;
            }

            StringBuilder text = new();
            text.AppendLine($"Scene: {SceneManager.GetActiveScene().name}");
            text.AppendLine($"Alignment: {services.Alignment.Alignment} ({services.Alignment.CurrentTier})");
            text.AppendLine($"Flags: {services.Flags.Export().Count}");
            text.AppendLine($"Run: {(services.RunProgress.IsRunActive ? "Active" : "Idle")}  Encounter {services.RunProgress.CurrentEncounterIndex}/{services.RunProgress.TotalEncounters}");
            text.AppendLine($"Inventory Entries: {services.Inventory.Items.Count}");
            text.AppendLine($"Settings File: {services.Settings.SettingsPath}");

            if (cachedCombat != null)
            {
                text.AppendLine($"Combat Player HP: {cachedCombat.CurrentPlayerHealth}");
                text.AppendLine($"Combat Enemy HP: {cachedCombat.CurrentEnemyHealth}");
                text.AppendLine($"Combat Resolved: {cachedCombat.EncounterResolved} ({cachedCombat.PendingExitReason})");
            }

            text.AppendLine($"Save Path: {services.Save.SavePath}");

            scroll = GUILayout.BeginScrollView(scroll, false, true);
            GUILayout.Label(text.ToString(), bodyStyle);
            GUILayout.EndScrollView();

            GUILayout.EndArea();
        }

        private void SetupStyles()
        {
            headerStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 14,
                fontStyle = FontStyle.Bold,
            };
            headerStyle.normal.textColor = new Color(0.95f, 0.95f, 0.95f, 1f);

            bodyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 12,
                richText = false,
                wordWrap = true,
            };
            bodyStyle.normal.textColor = new Color(0.9f, 0.9f, 0.9f, 1f);
        }
    }
}
