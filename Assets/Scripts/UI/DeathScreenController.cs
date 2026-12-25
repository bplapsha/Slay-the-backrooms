using UnityEngine;
using UnityEngine.SceneManagement;

namespace Slap.UI
{
    /// <summary>
    /// Shows death screen when player dies. Wire buttons to Restart() / GoToMainMenu().
    /// </summary>
    public class DeathScreenController : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private PlayerHealth playerHealth;
        [SerializeField] private GameObject deathPanel;

        [Header("Scenes")]
        [SerializeField] private string mainMenuSceneName = "MainMenu";

        [Header("Behaviour")]
        [SerializeField] private bool pauseOnDeath = true;

        private bool shown;

        private void Awake()
        {
            if (deathPanel != null)
                deathPanel.SetActive(false);
        }

        private void Start()
        {
            if (playerHealth == null)
                playerHealth = FindFirstObjectByType<PlayerHealth>();

            if (playerHealth != null)
                playerHealth.Died += OnPlayerDied;
        }

        private void OnDestroy()
        {
            if (playerHealth != null)
                playerHealth.Died -= OnPlayerDied;
        }

        private void OnPlayerDied()
        {
            Show();
        }

        public void Show()
        {
            if (shown) return;
            shown = true;

            if (deathPanel != null)
                deathPanel.SetActive(true);

            if (pauseOnDeath)
                Time.timeScale = 0f;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void Restart()
        {
            Time.timeScale = 1f;
            Scene active = SceneManager.GetActiveScene();
            SceneManager.LoadScene(active.buildIndex);
        }

        public void GoToMainMenu()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }
}
