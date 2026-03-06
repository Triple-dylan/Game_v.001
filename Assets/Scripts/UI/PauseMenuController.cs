using BlackLedger.Data;
using BlackLedger.Systems;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlackLedger.UI
{
    public sealed class PauseMenuController : MonoBehaviour
    {
        [SerializeField] private CanvasGroup root;
        [SerializeField] private SettingsMenuController settingsMenu;
        [SerializeField] private KeyCode toggleKey = KeyCode.Escape;
        [SerializeField] private bool allowReturnToHub = true;
        [SerializeField] private string mainMenuSceneName = "MainMenu_BlackLedger";

        private bool isPaused;

        private void Awake()
        {
            SetMenuVisible(false);
            if (settingsMenu != null)
            {
                settingsMenu.Close();
            }
        }

        private void Update()
        {
            if (!Input.GetKeyDown(toggleKey))
            {
                return;
            }

            if (settingsMenu != null && settingsMenu.IsVisible)
            {
                settingsMenu.Close();
                return;
            }

            if (isPaused)
            {
                Resume();
            }
            else
            {
                Pause();
            }
        }

        public void Pause()
        {
            isPaused = true;
            Time.timeScale = 0f;
            SetMenuVisible(true);
        }

        public void Resume()
        {
            if (settingsMenu != null)
            {
                settingsMenu.Close();
            }

            isPaused = false;
            Time.timeScale = 1f;
            SetMenuVisible(false);
        }

        public void OpenSettings()
        {
            settingsMenu?.Open();
        }

        public void CloseSettings()
        {
            settingsMenu?.Close();
        }

        public void ReturnToHub()
        {
            if (!allowReturnToHub || GameBootstrap.Services == null)
            {
                return;
            }

            Resume();
            GameBootstrap.Services.SceneFlow.ReturnToHub(RunExitReason.Victory);
            GameBootstrap.Instance?.RequestAutosave();
        }

        public void GoToMainMenu()
        {
            Resume();
            if (!string.IsNullOrWhiteSpace(mainMenuSceneName))
            {
                SceneManager.LoadScene(mainMenuSceneName, LoadSceneMode.Single);
            }
        }

        public void QuitGame()
        {
            Resume();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void SetMenuVisible(bool visible)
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
    }
}
