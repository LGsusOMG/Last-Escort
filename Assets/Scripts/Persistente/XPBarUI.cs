using UnityEngine;

public class XPBarUI : MonoBehaviour
{
    [Header("Sprites de la barra de XP")]
    public Sprite[] xpSprites;  // 0%, 25%, 50%, 75%, 100%

    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void OnEnable()
    {
        PlayerStats.XPChanged += UpdateBarSprite;
    }

    void OnDisable()
    {
        PlayerStats.XPChanged -= UpdateBarSprite;
    }

    void UpdateBarSprite(float fillAmount)
    {
        // elegir sprite según progreso
        int index = Mathf.Clamp(
            Mathf.RoundToInt(fillAmount * (xpSprites.Length - 1)),
            0,
            xpSprites.Length - 1
        );

        sr.sprite = xpSprites[index];
    }
}
