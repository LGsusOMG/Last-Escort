using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    [Header("Botones del Menú")]
    public Button playButton;
    public Button quitButton;

    [Header("Canvas")]
    public Canvas menuCanvas;

    private bool buttonsInitialized = false;
    private int primerNivel = 1;

    void Start()
    {
        Debug.Log("=== MENU MANAGER INICIADO ===");
        
        // Asegurar que el tiempo esté normalizado
        Time.timeScale = 1f;
        AudioListener.pause = false;
        
        // Pequeño delay para asegurar que todo esté inicializado
        Invoke(nameof(InitializeMenu), 0.05f);
    }

    private void InitializeMenu()
    {
        Debug.Log("Inicializando menú...");
        
        // Configurar canvas
        if (menuCanvas != null)
        {
            menuCanvas.sortingOrder = 0;
            if (!menuCanvas.gameObject.activeInHierarchy)
                menuCanvas.gameObject.SetActive(true);
        }

        // Configurar botones
        SetupButtons();
        
        // Forzar actualización del UI
        Canvas.ForceUpdateCanvases();
        
        buttonsInitialized = true;
        Debug.Log("Menú inicializado correctamente");
    }

    private void SetupButtons()
    {
        // PLAY BUTTON
        if (playButton != null)
        {
            playButton.onClick.RemoveAllListeners();
            playButton.onClick.AddListener(PlayGame);
            playButton.interactable = true;
            
            // Asegurar que el botón esté completamente activo
            if (!playButton.gameObject.activeInHierarchy)
                playButton.gameObject.SetActive(true);
                
            Debug.Log("PlayButton configurado");
        }
        else
        {
            Debug.LogError("PlayButton no asignado!");
        }

        // QUIT BUTTON
        if (quitButton != null)
        {
            quitButton.onClick.RemoveAllListeners();
            quitButton.onClick.AddListener(QuitGame);
            quitButton.interactable = true;
            
            if (!quitButton.gameObject.activeInHierarchy)
                quitButton.gameObject.SetActive(true);
                
            Debug.Log("QuitButton configurado");
        }
        else
        {
            Debug.LogError("QuitButton no asignado!");
        }

        // Forzar activación de TODOS los botones en la escena
        Invoke(nameof(ForceEnableAllButtons), 0.1f);
    }

    private void ForceEnableAllButtons()
    {
        Button[] allButtons = FindObjectsByType<Button>(FindObjectsSortMode.None);
        int enabledCount = 0;
        
        foreach (Button button in allButtons)
        {
            if (button != null)
            {
                button.interactable = true;
                enabledCount++;
                
                // Debug para verificar cada botón
                Debug.Log($"Botón habilitado: {button.name} - Interactable: {button.interactable}");
            }
        }
        
        Debug.Log($"Total de botones habilitados: {enabledCount}/{allButtons.Length}");
        
        // Verificar EventSystem una vez más
        CheckEventSystem();
    }

    private void CheckEventSystem()
    {
        EventSystem eventSystem = FindFirstObjectByType<EventSystem>();
        if (eventSystem != null)
        {
            Debug.Log($"EventSystem activo: {eventSystem.gameObject.name}");
            Debug.Log($"EventSystem enabled: {eventSystem.enabled}");
            Debug.Log($"GameObject active: {eventSystem.gameObject.activeInHierarchy}");
            
            // Verificar módulo de input
            StandaloneInputModule inputModule = eventSystem.GetComponent<StandaloneInputModule>();
            if (inputModule != null)
            {
                Debug.Log($"InputModule enabled: {inputModule.enabled}");
            }
        }
        else
        {
            Debug.LogError("NO hay EventSystem en la escena!");
        }
    }

    public void PlayGame()
    {
        if (!buttonsInitialized) return;

        Debug.Log("PlayGame presionado - Cargando Nivel");
        
        // Desactivar interacción temporalmente
        if (playButton != null) playButton.interactable = false;
        
        if (GameManager.instance != null)
        {
            GameManager.instance.LoadLevel(primerNivel);
        }
    }

    public void QuitGame()
    {
        if (!buttonsInitialized) return;
        
        Debug.Log("QuitGame presionado - Saliendo del juego");
        
        if (quitButton != null) quitButton.interactable = false;
        
        if (GameManager.instance != null)
        {
            GameManager.instance.QuitGame();
        }
        else
        {
            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                Application.Quit();
            #endif
        }
    }

    // Para debugging en el Editor
    private void Update()
    {
        // Verificar estado de botones periódicamente
        if (Time.frameCount % 60 == 0) // Cada 60 frames
        {
            if (playButton != null && !playButton.interactable)
            {
                Debug.LogWarning("PlayButton no es interactable! Reactivando...");
                playButton.interactable = true;
            }
        }
    }
}