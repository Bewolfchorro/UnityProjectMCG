using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class SonsAleatorios : MonoBehaviour
{
    [Header("Clipes de Áudio")]
    public AudioClip somAleatorio1;
    public AudioClip somAleatorio2;

    [Header("Intervalo entre Sons (segundos)")]
    public float tempoMinimo = 10f;
    public float tempoMaximo = 25f;

    [Header("Variação de Tom (Opcional)")]
    public bool variarPitch = true;
    public float pitchMinimo = 0.92f;
    public float pitchMaximo = 1.08f;

    private AudioSource fonteAudio;

    void Awake()
    {
        fonteAudio = GetComponent<AudioSource>();
    }

    void Start()
    {
        StartCoroutine(CicloSonsAleatorios());
    }

    IEnumerator CicloSonsAleatorios()
    {
        while (true)
        {
            // Espera um tempo aleatório antes de tocar o próximo som
            float espera = Random.Range(tempoMinimo, tempoMaximo);
            yield return new WaitForSeconds(espera);

            TocarSomAleatorio();
        }
    }

    public void TocarSomAleatorio()
    {
        AudioClip somEscolhido = null;

        if (somAleatorio1 != null && somAleatorio2 != null)
        {
            // Com números inteiros, Random.Range(0, 2) devolve 0 ou 1 (50% de hipótese cada)
            somEscolhido = (Random.Range(0, 2) == 0) ? somAleatorio1 : somAleatorio2;
        }
        else if (somAleatorio1 != null)
        {
            somEscolhido = somAleatorio1;
        }
        else if (somAleatorio2 != null)
        {
            somEscolhido = somAleatorio2;
        }

        if (somEscolhido != null && fonteAudio != null)
        {
            fonteAudio.pitch = variarPitch ? Random.Range(pitchMinimo, pitchMaximo) : 1f;
            fonteAudio.PlayOneShot(somEscolhido);
        }
    }
}