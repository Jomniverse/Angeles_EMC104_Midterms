using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource musicSources;
    [SerializeField] AudioSource SFXSource;

    public AudioClip background;
    public AudioClip back;
    public AudioClip confirm;
    public AudioClip test;

    private void Start()
    {
        musicSources.clip = background;
        musicSources.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        SFXSource.PlayOneShot(clip);
    }
}
