using UnityEngine;

public class ChaveColecionavel : MonoBehaviour
{
    [Header("Animação da Chave")]
    public float velocidadeRotacao = 90f;
    public float velocidadeFlutuar = 2.5f;
    public float alturaFlutuar = 0.15f;

    [Header("Áudio")]
    public AudioClip somApanhar;

    private Vector3 posicaoInicial;
    private bool apanhada = false;

    void Start()
    {
        posicaoInicial = transform.position;
    }

    void Update()
    {
        transform.Rotate(Vector3.up, velocidadeRotacao * Time.deltaTime, Space.World);

        float novoY = posicaoInicial.y + Mathf.Sin(Time.time * velocidadeFlutuar) * alturaFlutuar;
        transform.position = new Vector3(posicaoInicial.x, novoY, posicaoInicial.z);
    }

    void OnTriggerEnter(Collider other)
    {
        if (apanhada) return;

        if (other.CompareTag("Player") ||
            other.transform.root.CompareTag("Player") ||
            other.GetComponentInParent<CharacterController>() != null)
        {
            Apanhar();
        }
    }

    void Apanhar()
    {
        apanhada = true;
        CadeadoSaida.AdicionarChave();

        if (somApanhar != null)
        {
            AudioSource.PlayClipAtPoint(somApanhar, transform.position);
        }

        Destroy(gameObject);
    }
}