using UnityEngine;

public class BackgroundMusic : MonoBehaviour
{
    public AudioSource musicSource;
    public AudioClip funeralMarch;
    [Range(0f, 1f)] public float volume = 0.4f;

    private static BackgroundMusic instance;

    private void Awake()
    {
        // Evita que se creen 2 AudioManagers si recargas escena
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        DontDestroyOnLoad(gameObject);

        if (musicSource == null)
            musicSource = GetComponent<AudioSource>();

        if (musicSource == null)
            musicSource = gameObject.AddComponent<AudioSource>();

        musicSource.loop = true;
        musicSource.playOnAwake = false;
        musicSource.volume = volume;
        musicSource.spatialBlend = 0f; // 2D

        if (funeralMarch != null)
        {
            musicSource.clip = funeralMarch;
            if (!musicSource.isPlaying)
                musicSource.Play();
        }
    }
}
