using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource MusicSource;
    public AudioSource SFXSource;

    public AudioClip musicafesta;
    public AudioClip musicassasino;
    public AudioClip bodyfall;
    public AudioClip clothes;
    public AudioClip drink;
    public AudioClip kill;
    public AudioClip killerClothes;
    public AudioClip knifeTask;
    public AudioClip WireCut;
    public AudioClip door;
    void Start()
    {
        MusicSource.clip = musicafesta;
        MusicSource.Play();
    }

    public void SFXPlay(AudioClip clip)
    {
        SFXSource.PlayOneShot(clip);
    }
}
