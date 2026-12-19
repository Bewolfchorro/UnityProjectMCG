using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class NarizEasterEgg : MonoBehaviour
{
    public AudioClip somNariz;
    private AudioSource fonteAudio;

    void Awake()
    {
        fonteAudio = GetComponent<AudioSource>();
    }

    public void TocarSom()
    {
        if (somNariz != null && fonteAudio != null)
        {
            fonteAudio.PlayOneShot(somNariz);
        }
    }
}