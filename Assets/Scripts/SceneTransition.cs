using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    [Header("Nombre de la siguiente escena")]
    public string nextSceneName;

    void OnTriggerEnter2D(Collider2D other)
    {
        // Verifica que sea el jugador
        if (other.CompareTag("Player"))
        {
            // Carga la siguiente escena
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
