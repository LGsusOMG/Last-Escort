using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Configuración de Audio")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Clips de Audio")]
    public AudioClip backgroundMusic;
    public AudioClip jumpSound;
    public AudioClip deathSound;
    public AudioClip heartSound;
    public AudioClip gameOverSound;
    public AudioClip winSound;
    public AudioClip sierraSound;

    [Header("Configuración de Volumen Inicial")]
    [Range(0f, 1f)]
    public float initialMusicVolume = 0.7f;
    [Range(0f, 1f)]
    public float initialSFXVolume = 0.8f;
    public bool usePlayerPrefs = true;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        LoadVolumeSettings(); // Cargar configuraciones guardadas
        PlayBackgroundMusic();
    }

    public void PlayBackgroundMusic()
    {
        if (musicSource != null && backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    // Métodos específicos para diferentes sonidos
    public void PlayJumpSound()
    {
        PlaySFX(jumpSound);
    }

    public void PlayDeathSound()
    {
        PlaySFX(deathSound);
    }

    public void PlayHeartSound()
    {
        PlaySFX(heartSound);
    }

    public void PlayGameOver()
    {
        StopAllAudio(); // ← Detener todos los audios primero
        PlaySFX(gameOverSound);
    }

    public void PlayWin()
    {
        StopAllAudio(); // ← Detener todos los audios primero
        PlaySFX(winSound);
    }

    // Nuevo método para detener todos los audios
    public void StopAllAudio()
    {
        if (musicSource != null && musicSource.isPlaying)
        {
            musicSource.Stop();
        }

        if (sfxSource != null && sfxSource.isPlaying)
        {
            sfxSource.Stop();
        }
    }

    // Método para detener solo los SFX pero mantener la música
    public void StopAllSFX()
    {
        if (sfxSource != null && sfxSource.isPlaying)
        {
            sfxSource.Stop();
        }
    }

    // Control de volumen
    public void SetMusicVolume(float volume)
    {
        if (musicSource != null)
        {
            musicSource.volume = volume;
        }
    }

    public void SetSFXVolume(float volume)
    {
        if (sfxSource != null)
        {
            sfxSource.volume = volume;
        }
    }

    // Pausar/reanudar música
   

    

    // Métodos para UI Sliders (reciben valores 0-1)
    public void OnMusicVolumeChanged(float volume)
    {
        SetMusicVolume(volume);
        // Opcional: guardar la preferencia
        PlayerPrefs.SetFloat("MusicVolume", volume);
    }

    public void OnSFXVolumeChanged(float volume)
    {
        SetSFXVolume(volume);
        // Opcional: guardar la preferencia
        PlayerPrefs.SetFloat("SFXVolume", volume);
    }

    // Cargar volúmenes guardados o usar configuración inicial
    private void LoadVolumeSettings()
    {
        float musicVol, sfxVol;

        if (usePlayerPrefs)
        {
            // Usar configuraciones guardadas, con valores iniciales como fallback
            musicVol = PlayerPrefs.GetFloat("MusicVolume", initialMusicVolume);
            sfxVol = PlayerPrefs.GetFloat("SFXVolume", initialSFXVolume);
        }
        else
        {
            // Usar solo los valores iniciales configurados
            musicVol = initialMusicVolume;
            sfxVol = initialSFXVolume;
        }
        
        SetMusicVolume(musicVol);
        SetSFXVolume(sfxVol);
        
        Debug.Log($"AudioManager: Volumen Música: {musicVol:F2}, SFX: {sfxVol:F2}");
    }
}