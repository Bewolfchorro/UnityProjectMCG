using UnityEngine;

public class QuedaDoTeto : MonoBehaviour
{
    [Header("Referências")]
    public Animator animadorModelo;
    public GameObject modeloVisual;
    public AudioSource fonteSomImpacto;
    public AudioClip somQueda;

    [Header("Ajustes")]
    public float atrasoSomImpacto = 0.32f;

    private bool jaCaiu = false;

    void Start()
    {
        // Esconde a malha visual até o jogador entrar no Trigger (evita atravessar tetos baixos)
        if (modeloVisual != null)
        {
            modeloVisual.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (jaCaiu) return;

        if (other.CompareTag("Player") ||
            other.transform.root.CompareTag("Player") ||
            other.GetComponentInParent<CharacterController>() != null)
        {
            jaCaiu = true;

            if (modeloVisual != null)
            {
                modeloVisual.SetActive(true);
            }

            if (animadorModelo != null)
            {
                animadorModelo.SetTrigger("Cair");
            }

            if (fonteSomImpacto != null && somQueda != null)
            {
                Invoke(nameof(TocarSomChao), atrasoSomImpacto);
            }
        }
    }

    void TocarSomChao()
    {
        fonteSomImpacto.PlayOneShot(somQueda);
    }
}