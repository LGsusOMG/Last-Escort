using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public int xp;
    public int level;

    [Header("Sistema de Nivel")]
    public int xpToNextLevel = 100;   // XP que requiere cada nivel 

    // Evento opcional para actualizar UI
    public delegate void OnXPChanged(float fillAmount);
    public static event OnXPChanged XPChanged;

    void Awake()
    {
        LoadData(); // Cargar datos persistentes apenas inicia el juego
    }

    // ----------------------------------------------------------
    //             FUNCIONES PARA MANEJO DE XP
    // ----------------------------------------------------------

    public void AddXP(int amount)
    {
        xp += amount;

        // Si llego al siguiente nivel
        if (xp >= xpToNextLevel)
        {
            LevelUp();
        }

        UpdateXPBar();
        SaveData();
    }

    void LevelUp()
    {
        xp -= xpToNextLevel;
        level++;

        // aqui podemos aumentar dificultad, vida, daño, etc
        Debug.Log("Subiste a nivel " + level);
    }

    // ----------------------------------------------------------
    //            FUNCIONES PARA LA BARRA DE NIVEL
    // ----------------------------------------------------------
    void UpdateXPBar()
    {
        float fill = (float)xp / xpToNextLevel;

        // Notificar a la UI
        XPChanged?.Invoke(fill);
    }

    // ----------------------------------------------------------
    //                 MANEJO DE DATOS PERSISTENTES
    // ----------------------------------------------------------

    void SaveData()
    {
        PlayerData data = new PlayerData();
        data.xp = xp;
        data.level = level;

        SaveSystem.SavePlayer(data);
    }

    void LoadData()
    {
        PlayerData data = SaveSystem.LoadPlayer();

        xp = data.xp;
        level = data.level;

        // Actualizar barra con los valores cargados
        UpdateXPBar();
    }
}
