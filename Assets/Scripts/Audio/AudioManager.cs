using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Аудио источники (Audio Sources)")]
    public AudioSource bgmSource; // Для фоновой музыки
    public AudioSource sfxSource; // Для всех остальных звуков

    [Header("Аудио клипы (Audio Clips)")]
    public AudioClip bgMusic;      // фон.mp3
    public AudioClip buttonClick;  // кнопки.mp3
    public AudioClip pearlSound;   // жемчужина.mp3
    public AudioClip bubbleSound;  // пузырь.mp3
    public AudioClip lifeLost;     // жизнь пропала.mp3
    public AudioClip timeOut;      // время вышло.mp3
    public AudioClip fishDied;     // рыбка умерла.mp3
    public AudioClip levelWin;     // уровень пройден успешно.mp3

    void Awake()
    {
        // Делаем так, чтобы скрипт не удалялся при перезагрузке сцены
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        // Включаем фоновую музыку
        if (bgmSource != null && bgMusic != null)
        {
            bgmSource.clip = bgMusic;
            bgmSource.loop = true;
            bgmSource.Play();
        }
    }

    // Метод для воспроизведения любых коротких звуков
    public void PlaySFX(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    // Метод для кнопок 
    public void PlayButtonSound()
    {
        PlaySFX(buttonClick);
    }
}