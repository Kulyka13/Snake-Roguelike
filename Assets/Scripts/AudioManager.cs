using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Джерела звуку")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Фонова музика")]
    public AudioClip menuMusic;
    public AudioClip gameMusic;
    public string mainMenuSceneName = "MainMenu";

    [Header("Базові звуки геймплею та UI")]
    public AudioClip buttonClick;       // Клік у меню
    public AudioClip snakeTurn;         // Поворот змійки
    public AudioClip dash;              // Звук ривка
    public AudioClip eatApple;          // Укус яблука
    public AudioClip eatMiniApple;      // Поїдання малих яблук
    public AudioClip eatRottenApple;    // Поїдання гнилих яблук
    public AudioClip mutagenSpawn;      // Поява бонусу
    public AudioClip mutagenPickup;     // Підбір яблука з модифікаторами
    public AudioClip gameOver;          // Програш зіткнення

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForScene(scene.name);
    }

    public void PlayMusicForScene(string sceneName)
    {
        if (musicSource == null) return;

        AudioClip targetClip = sceneName == mainMenuSceneName ? menuMusic : gameMusic;
        if (targetClip == null || musicSource.clip == targetClip) return;

        musicSource.clip = targetClip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void PlaySFX(AudioClip clip, float volumeScale = 1f)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip, volumeScale);
        }
    }

    public void PlayClick() => PlaySFX(buttonClick);
    public void PlayTurn() => PlaySFX(snakeTurn, 0.6f);
    public void PlayEatApple() => PlaySFX(eatApple);
    public void PlayEatMiniApple() => PlaySFX(eatMiniApple);
    public void PlayEatRottenApple() => PlaySFX(eatRottenApple);
    public void PlayMutagenSpawn() => PlaySFX(mutagenSpawn);
    public void PlayMutagenPickup() => PlaySFX(mutagenPickup);
    public void PlayGameOver() => PlaySFX(gameOver);
    public void PlayDash() => PlaySFX(dash);
}