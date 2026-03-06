using System.Collections.Generic;
using System.Linq;
using BlackLedger.Combat;
using BlackLedger.Data;
using BlackLedger.Systems;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace BlackLedger.UI
{
    public sealed class MainMenuController : MonoBehaviour
    {
        [SerializeField] private SettingsMenuController settingsMenu;
        [SerializeField] private string hubSceneName = "Hub_Undercathedral";
        [SerializeField] private string combatSceneName = "Combat_Sandbox";
        [SerializeField] private GameObject totemSelectionPanel;
        [SerializeField] private Button[] totemOptionButtons = new Button[3];
        [SerializeField] private Text[] totemOptionLabels = new Text[3];

        private readonly List<TotemDefinitionSO> totemOptions = new();

        private void Start()
        {
            Time.timeScale = 1f;
            settingsMenu?.Close();
            if (totemSelectionPanel != null)
            {
                totemSelectionPanel.SetActive(false);
            }
        }

        public void StartRun()
        {
            if (GameBootstrap.Services == null)
            {
                if (!string.IsNullOrWhiteSpace(hubSceneName))
                {
                    SceneManager.LoadScene(hubSceneName, LoadSceneMode.Single);
                }

                return;
            }

            BuildTotemOptions();
            if (totemOptions.Count == 0)
            {
                BeginRunWithTotem(string.Empty);
                return;
            }

            if (totemSelectionPanel == null || totemOptionButtons == null || totemOptionButtons.Length < 3)
            {
                BeginRunWithTotem(totemOptions[0].TotemId);
                return;
            }

            OpenTotemSelectionPanel();
        }

        public void OpenCombatSandbox()
        {
            if (GameBootstrap.Services != null && !GameBootstrap.Services.RunState.IsRunActive)
            {
                GameBootstrap.Services.RunState.StartNewRun(string.Empty);
            }

            if (!string.IsNullOrWhiteSpace(combatSceneName))
            {
                SceneManager.LoadScene(combatSceneName, LoadSceneMode.Single);
            }
        }

        public void OpenSettings()
        {
            settingsMenu?.Open();
        }

        public void CloseSettings()
        {
            settingsMenu?.Close();
        }

        public void SelectTotemOption0()
        {
            SelectTotem(0);
        }

        public void SelectTotemOption1()
        {
            SelectTotem(1);
        }

        public void SelectTotemOption2()
        {
            SelectTotem(2);
        }

        public void CancelTotemSelection()
        {
            if (totemSelectionPanel != null)
            {
                totemSelectionPanel.SetActive(false);
            }
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void BuildTotemOptions()
        {
            totemOptions.Clear();
            if (GameBootstrap.Services?.Config?.totemPool == null)
            {
                return;
            }

            List<TotemDefinitionSO> pool = GameBootstrap.Services.Config.totemPool
                .Where(totem => totem != null)
                .ToList();
            if (pool.Count == 0)
            {
                return;
            }

            DeckRuntimeState.Shuffle(pool);
            int count = Mathf.Min(3, pool.Count);
            for (int i = 0; i < count; i++)
            {
                totemOptions.Add(pool[i]);
            }
        }

        private void OpenTotemSelectionPanel()
        {
            totemSelectionPanel.SetActive(true);
            for (int i = 0; i < 3; i++)
            {
                bool enabled = i < totemOptions.Count;
                if (totemOptionButtons != null && i < totemOptionButtons.Length && totemOptionButtons[i] != null)
                {
                    totemOptionButtons[i].gameObject.SetActive(enabled);
                }

                if (totemOptionLabels != null && i < totemOptionLabels.Length && totemOptionLabels[i] != null)
                {
                    totemOptionLabels[i].text = enabled
                        ? $"{totemOptions[i].DisplayName}\n{totemOptions[i].Description}"
                        : string.Empty;
                }
            }
        }

        private void SelectTotem(int index)
        {
            if (index < 0 || index >= totemOptions.Count)
            {
                return;
            }

            BeginRunWithTotem(totemOptions[index].TotemId);
        }

        private void BeginRunWithTotem(string totemId)
        {
            if (totemSelectionPanel != null)
            {
                totemSelectionPanel.SetActive(false);
            }

            if (GameBootstrap.Services != null)
            {
                GameBootstrap.Services.RunState.StartNewRun(totemId);
                GameBootstrap.Instance?.RequestAutosave();
            }

            if (!string.IsNullOrWhiteSpace(hubSceneName))
            {
                SceneManager.LoadScene(hubSceneName, LoadSceneMode.Single);
            }
        }
    }
}
