using UnityEngine;

public class AudioManager : MonoBehaviour
{
    // The single instance that other scripts can access
    public static AudioManager audioInstance { get; private set; }

    [SerializeField] int masterVolume = 100;
    [SerializeField] int musicVolume = 100;
    [SerializeField] int sfxVolume = 100;

    void Awake()
    {
        // If an instance doesn't exist yet, make this one the instance
        if (audioInstance == null)
        {
            audioInstance = this;

            // Optional: Keep the AudioManager when changing scenes
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            // Prevent duplicate AudioManagers
            Destroy(gameObject);
        }
    }

    public void SetMasterVolume(int volume)
    {
        masterVolume = volume;
        // Apply the master volume to the audio system
    }

    public int GetMasterVolume()
    {
        return masterVolume;
    }

    public void SetMusicVolume(int volume)
    {
        musicVolume = volume;
        // Apply the music volume to the audio system
    }

    public int GetMusicVolume()
    {
        return musicVolume;
    }

    public void SetSFXVolume(int volume)
    {
        sfxVolume = volume;
        // Apply the SFX volume to the audio system
    }

    public int GetSFXVolume()
    {
        return sfxVolume;
    }

    public void PlaySound(Transform transform, AudioClip clip, float volume)
    {
        float finalVolume = volume
            * (masterVolume / 100f)
            * (sfxVolume / 100f);

        AudioSource.PlayClipAtPoint(
            clip,
            transform.position,
            finalVolume
        );
    }

    public void PlaySound(AudioClip clip, Vector3 position, float volume)
    {
        float finalVolume =
            volume *
            (masterVolume / 100f) *
            (sfxVolume / 100f);

        AudioSource.PlayClipAtPoint(
            clip,
            position,
            finalVolume
        );
    }

    public void PlayMusic(AudioClip clip, float volume)
    {
        float finalVolume = volume
            * (masterVolume / 100f)
            * (musicVolume / 100f);

        AudioSource.PlayClipAtPoint(
            clip,
            Camera.main.transform.position,
            finalVolume
        );
    }

}