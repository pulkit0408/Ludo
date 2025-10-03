using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Background Music")]
    public AudioClip backgroundMusic;
    [Range(0f, 1f)]
    public float musicVolume = 0.5f;

    [Header("Sound Effects")]
    public AudioClip buttonClickSound;
    public AudioClip playerMovementSound;
    public AudioClip gamePanelEnterSound;
    public AudioClip pieceKilledSound;
    public AudioClip pieceFromStartSound;
    public AudioClip winSound;
    public AudioClip diceRollSound;
    public AudioClip pieceCompletedSound;

    [Header("Settings")]
    [Range(0f, 1f)]
    public float sfxVolume = 1f;

    private bool isGamePanelActive = false;

    // Store original volumes for mute/unmute functionality
    private float originalMusicVolume;
    private float originalSFXVolume;

    private void Awake()
    {
        // Singleton pattern - keep this instance across scenes
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Set up audio sources if not assigned
            if (musicSource == null)
                musicSource = gameObject.AddComponent<AudioSource>();
            if (sfxSource == null)
                sfxSource = gameObject.AddComponent<AudioSource>();

            SetupAudioSources();
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void SetupAudioSources()
    {
        // Configure music source
        musicSource.clip = backgroundMusic;
        musicSource.loop = true;
        musicSource.volume = musicVolume;
        musicSource.playOnAwake = false;

        // Configure SFX source
        sfxSource.loop = false;
        sfxSource.playOnAwake = false;
        sfxSource.volume = sfxVolume;
    }

    private void Start()
    {
        PlayBackgroundMusic();

        // Store original volumes
        originalMusicVolume = musicVolume;
        originalSFXVolume = sfxVolume;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Reset game panel state when scene changes
        isGamePanelActive = false;

        // Resume background music when entering any scene (if not playing)
        if (!musicSource.isPlaying && !isGamePanelActive)
        {
            PlayBackgroundMusic();
        }
    }

    #region Background Music Control

    public void PlayBackgroundMusic()
    {
        if (backgroundMusic != null && !isGamePanelActive)
        {
            if (!musicSource.isPlaying)
            {
                musicSource.Play();
            }
        }
    }

    public void StopBackgroundMusic()
    {
        if (musicSource.isPlaying)
        {
            musicSource.Stop();
        }
    }

    #endregion

    #region Game Panel Control

    public void OnGamePanelActivated()
    {
        isGamePanelActive = true;
        StopBackgroundMusic();
        PlaySFX(gamePanelEnterSound);
        Debug.Log("Game Panel Activated - Background music stopped");
    }

    public void OnGamePanelDeactivated()
    {
        isGamePanelActive = false;
        PlayBackgroundMusic();
        Debug.Log("Game Panel Deactivated - Background music resumed");
    }

    #endregion

    #region Sound Effects

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip, sfxVolume);
        }
    }

    public void PlayButtonClick()
    {
        PlaySFX(buttonClickSound);
    }

    public void PlayPlayerMovement()
    {
        PlaySFX(playerMovementSound);
    }

    public void PlayPieceKilled()
    {
        PlaySFX(pieceKilledSound);
    }

    public void PlayPieceFromStart()
    {
        PlaySFX(pieceFromStartSound);
    }

    public void PlayWinSound()
    {
        PlaySFX(winSound);
    }

    public void PlayDiceRoll()
    {
        PlaySFX(diceRollSound);
    }

    public void PlayPieceCompleted()
    {
        PlaySFX(pieceCompletedSound);
    }

    #endregion

    #region Volume Control

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        musicSource.volume = musicVolume;

        // Update original volume if not muted (volume > 0)
        if (volume > 0)
            originalMusicVolume = volume;
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        sfxSource.volume = sfxVolume;

        // Update original volume if not muted (volume > 0)
        if (volume > 0)
            originalSFXVolume = volume;
    }

    // Methods for mute/unmute functionality
    public void MuteAllAudio()
    {
        musicSource.mute = true;
        sfxSource.mute = true;
    }

    public void UnmuteAllAudio()
    {
        musicSource.mute = false;
        sfxSource.mute = false;

        // Restore original volumes
        SetMusicVolume(originalMusicVolume);
        SetSFXVolume(originalSFXVolume);
    }

    public bool IsAudioMuted()
    {
        return musicSource.mute && sfxSource.mute;
    }

    #endregion

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}