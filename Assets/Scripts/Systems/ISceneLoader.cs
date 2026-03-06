using UnityEngine.SceneManagement;

namespace BlackLedger.Systems
{
    public interface ISceneLoader
    {
        void LoadScene(string sceneName, LoadSceneMode mode);
    }

    public sealed class UnitySceneLoader : ISceneLoader
    {
        public void LoadScene(string sceneName, LoadSceneMode mode)
        {
            SceneManager.LoadScene(sceneName, mode);
        }
    }
}
