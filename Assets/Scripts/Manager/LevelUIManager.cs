using UnityEngine;
using UnityEngine.UI;

namespace LastEscort.Manager
{
    public class LevelUIManager : MonoBehaviour
    {
        [Header("Botones")]
        public GameObject botonPausa;
        [Header("UI Panels")]
        public GameObject pausePanel;
        public GameObject gameOverPanel;
        public GameObject winPanel;

        private void Start()
        {
            // Asegurar que los paneles estén desactivados al inicio
            if (pausePanel != null) pausePanel.SetActive(false);
            if (gameOverPanel != null) gameOverPanel.SetActive(false);
            if (winPanel != null) winPanel.SetActive(false);

            // Configurar botones
            SetupButtonListeners();
        }

        private void SetupButtonListeners()
        {
            // Configurar botón de pausa
            if (botonPausa != null)
            {
                Button pauseButton = botonPausa.GetComponent<Button>();
                if (pauseButton != null)
                {
                    pauseButton.onClick.AddListener(PauseGame);
                }
            }

            // Configurar botones del panel de pausa
            if (pausePanel != null)
            {
                Button[] buttons = pausePanel.GetComponentsInChildren<Button>();
                foreach (Button button in buttons)
                {
                    if (button.name.Contains("REANUDAR"))
                    {
                        button.onClick.AddListener(ResumeGame);
                    }
                    else if (button.name.Contains("REINICIAR"))
                    {
                        button.onClick.AddListener(() => GameManager.instance.RestartGame());
                    }
                    else if (button.name.Contains("MENU"))
                    {
                        button.onClick.AddListener(() => GameManager.instance.GoToMenu());
                    }
                    else if (button.name.Contains("SALIR"))
                    {
                        button.onClick.AddListener(() => GameManager.instance.QuitGame());
                    }
                }
            }

            // Configurar botones del game over
            if (gameOverPanel != null)
            {
                Button[] buttons = gameOverPanel.GetComponentsInChildren<Button>();
                foreach (Button button in buttons)
                {
                    if (button.name.Contains("REINICIAR"))
                    {
                        button.onClick.AddListener(() => GameManager.instance.RestartGame());
                    }
                    if (button.name.Contains("MENU"))
                    {
                        button.onClick.AddListener(() => GameManager.instance.GoToMenu());
                    }
                    if (button.name.Contains("SALIR"))
                    {
                        button.onClick.AddListener(() => GameManager.instance.QuitGame());
                    }
                }
            }

            // Configurar botones del panel de victoria
            if (winPanel != null)
            {
                Button[] buttons = winPanel.GetComponentsInChildren<Button>();
                foreach (Button button in buttons)
                {
                    if (button.name.Contains("MENU"))
                    {
                        button.onClick.AddListener(() => GameManager.instance.GoToMenu());
                    }
                    if (button.name.Contains("SALIR"))
                    {
                        button.onClick.AddListener(() => GameManager.instance.QuitGame());
                    }
                }
            }
        }

        private void Update()
        {
            // La pausa ahora se maneja a través del GameManager
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePauseUI();
            }
        }

        private void TogglePauseUI()
        {
            if (gameOverPanel != null && gameOverPanel.activeSelf) return;

            bool isPaused = GameManager.instance.isPaused;

            if (pausePanel != null)
            {
                pausePanel.SetActive(isPaused);
            }
        }

        public void ResumeGame()
        {
            GameManager.instance.TogglePause();
            if (pausePanel != null)
            {
                pausePanel.SetActive(false);
            }
        }

        public void PauseGame()
        {
            GameManager.instance.TogglePause();
            if (pausePanel != null)
            {
                pausePanel.SetActive(GameManager.instance.isPaused);
            }
        }

        public void ShowGameOver()
        {
            if (gameOverPanel != null)
            {
                gameOverPanel.SetActive(true);
            }
        }


        private int GetCurrentLevelNumber()
        {
            string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            
            // Probar diferentes formatos de nombre de nivel
            if (sceneName.StartsWith("Level_"))
            {
                string levelStr = sceneName.Replace("Level_", "");
                int levelNumber;
                if (int.TryParse(levelStr, out levelNumber))
                {
                    return levelNumber;
                }
            }
            else if (sceneName.StartsWith("Level"))
            {
                string levelStr = sceneName.Replace("Level", "");
                int levelNumber;
                if (int.TryParse(levelStr, out levelNumber))
                {
                    return levelNumber;
                }
            }
            
            // Si no se puede determinar, usar 1 como fallback
            Debug.LogWarning($"No se pudo determinar el número del nivel desde: {sceneName}");
            return 1;
        }
    }
}