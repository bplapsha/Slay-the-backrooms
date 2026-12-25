using UnityEngine;
using UnityEngine.SceneManagement;

namespace Slap.UI
{
    /// <summary>
    /// Main menu actions. Attach to a Canvas/manager object in MainMenu scene.
    /// Buttons can call these via UnityEvent, or use SceneLoader.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private string gameSceneName = "SampleScene";

        private void Start()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void Play()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(gameSceneName);
        }

        public void Quit()
        {
            Time.timeScale = 1f;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
