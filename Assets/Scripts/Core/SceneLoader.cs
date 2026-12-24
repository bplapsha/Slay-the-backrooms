using UnityEngine;
using UnityEngine.SceneManagement;

namespace Slap.Core
{
    /// <summary>
    /// Public scene methods for UI Buttons / UnityEvents (main menu, pause menu, triggers).
    /// </summary>
    public class SceneLoader : MonoBehaviour
    {
        [Header("Optional defaults")]
        [SerializeField] private string mainMenuSceneName = "MainMenu";
        [SerializeField] private string firstLevelSceneName = "Level_01";

        // UnityEvent-friendly (no args)
        public void LoadMainMenu()
        {
            LoadScene(mainMenuSceneName);
        }

        // UnityEvent-friendly (no args)
        public void LoadFirstLevel()
        {
            LoadScene(firstLevelSceneName);
        }

        // UnityEvent-friendly (string)
        public void LoadScene(string sceneName)
        {
            if (string.IsNullOrWhiteSpace(sceneName))
            {
                Debug.LogWarning("SceneLoader.LoadScene: sceneName is empty.", this);
                return;
            }

            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }

        // UnityEvent-friendly (int)
        public void LoadSceneByBuildIndex(int buildIndex)
        {
            if (buildIndex < 0 || buildIndex >= SceneManager.sceneCountInBuildSettings)
            {
                Debug.LogWarning($"SceneLoader.LoadSceneByBuildIndex: invalid build index {buildIndex}.", this);
                return;
            }

            Time.timeScale = 1f;
            SceneManager.LoadScene(buildIndex);
        }

        // UnityEvent-friendly (no args)
        public void ReloadCurrentScene()
        {
            Time.timeScale = 1f;
            Scene activeScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(activeScene.buildIndex);
        }

        // UnityEvent-friendly (no args)
        public void LoadNextScene()
        {
            int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
            if (nextIndex >= SceneManager.sceneCountInBuildSettings)
            {
                Debug.LogWarning("SceneLoader.LoadNextScene: no next scene in Build Settings.", this);
                return;
            }

            Time.timeScale = 1f;
            SceneManager.LoadScene(nextIndex);
        }

        // UnityEvent-friendly (no args)
        public void QuitGame()
        {
            Time.timeScale = 1f;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        // UnityEvent-friendly (float) - useful for simple settings hooks
        public void SetTimeScale(float value)
        {
            Time.timeScale = Mathf.Clamp(value, 0f, 2f);
        }
    }
}
