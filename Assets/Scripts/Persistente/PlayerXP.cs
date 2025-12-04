using UnityEngine;
using UnityEngine.UI;

public class PlayerXP : MonoBehaviour
{
    [Header("XP UI")]
    public Slider xpSlider;              // slider
    public Image levelImage;             // numero
    public Sprite[] numberSprites;       // sprites 0-9

    [Header("XP Stats")]
    public int level = 0;
    public float currentXP = 0;
    public float xpToNextLevel = 100;

    private void Start()
    {
        if (xpSlider != null)
        {
            xpSlider.minValue = 0;
            xpSlider.maxValue = xpToNextLevel;
            xpSlider.value = currentXP;
        }
        else
        {
            Debug.LogWarning("PlayerXP: 'xpSlider' is not assigned on " + gameObject.name);
        }

        UpdateLevelSprite();
    }

    public void AddXP(float amount)
    {
        currentXP += amount;

        if (currentXP >= xpToNextLevel)
        {
            currentXP -= xpToNextLevel;
            level++;
            UpdateLevelSprite();
        }

        if (xpSlider != null)
            xpSlider.value = currentXP;
    }

    void UpdateLevelSprite()
    {
        if (numberSprites == null || numberSprites.Length == 0)
        {
            Debug.LogWarning("PlayerXP: 'numberSprites' is not assigned or empty on " + gameObject.name);
            return;
        }

        if (levelImage == null)
        {
            Debug.LogWarning("PlayerXP: 'levelImage' is not assigned on " + gameObject.name);
            return;
        }

        int digit = Mathf.Clamp(level, 0, numberSprites.Length - 1);
        Sprite spriteToSet = numberSprites[digit];
        if (spriteToSet == null)
        {
            Debug.LogWarning($"PlayerXP: numberSprites[{digit}] is null on {gameObject.name}");
            levelImage.sprite = null;
            return;
        }

        levelImage.sprite = spriteToSet;
    }
}
