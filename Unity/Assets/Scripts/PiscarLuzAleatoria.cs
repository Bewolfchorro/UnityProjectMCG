using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Light))]
public class PiscarLuzAleatoria : MonoBehaviour
{
    [Header("Tempo entre rajadas (segundos)")]
    public float intervaloMinimo = 3f;
    public float intervaloMaximo = 8f;

    [Header("Configuração do Piscar Rápido")]
    public int piscadasMinimas = 3;
    public int piscadasMaximas = 7;
    public float duracaoFlashMin = 0.03f;
    public float duracaoFlashMax = 0.09f;

    [Header("Intensidade e Som (Opcional)")]
    public float intensidadeFlash = 1.5f;
    public AudioSource fonteSom;
    public AudioClip somCurtoCircuito;

    private Light luz;

    void Awake()
    {
        luz = GetComponent<Light>();
    }

    void Start()
    {
        luz.enabled = false;
        StartCoroutine(CicloPiscar());
    }

    IEnumerator CicloPiscar()
    {
        while (true)
        {
            float espera = Random.Range(intervaloMinimo, intervaloMaximo);
            yield return new WaitForSeconds(espera);

            int totalPiscadas = Random.Range(piscadasMinimas, piscadasMaximas + 1);

            for (int i = 0; i < totalPiscadas; i++)
            {
                luz.intensity = Random.Range(intensidadeFlash * 0.7f, intensidadeFlash * 1.2f);
                luz.enabled = true;

                if (fonteSom != null && somCurtoCircuito != null && i == 0)
                {
                    fonteSom.PlayOneShot(somCurtoCircuito);
                }

                yield return new WaitForSeconds(Random.Range(duracaoFlashMin, duracaoFlashMax));

                luz.enabled = false;
                yield return new WaitForSeconds(Random.Range(duracaoFlashMin, duracaoFlashMax * 1.5f));
            }

            luz.enabled = false;
        }
    }
}