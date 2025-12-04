using UnityEngine;

public class PlayerHealthBar : MonoBehaviour
{
    [Header("Sprites de la barra de vida (6 niveles)")]
    public Sprite[] healthSprites; // Arrastra aquí los 6 sprites en orden

    [Header("Referencia al Renderer")]
    public SpriteRenderer barRenderer;

    [Header("Referencia al script de vida")]
    public PlayerHealth playerHealth;

    void Update()
    {
        UpdateHealthBar();
    }

    void UpdateHealthBar()
    {
        if (playerHealth == null || barRenderer == null || healthSprites.Length == 0)
            return;

        // Proporción de vida entre 0 y 1
        float healthPercent = (float)playerHealth.currentHealth / (float)playerHealth.maxHealth;

        // Convertimos proporción en índice de sprite (0–5)
        int index = Mathf.Clamp(Mathf.RoundToInt(healthPercent * (healthSprites.Length - 1)), 0, healthSprites.Length - 1);

        barRenderer.sprite = healthSprites[index];
    }
}
