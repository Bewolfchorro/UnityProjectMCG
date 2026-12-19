using System.Collections;
using UnityEngine;

public class AparicaoAleatoria : MonoBehaviour
{
    [Header("Referências")]
    public GameObject boneco;
    public Transform[] pontosAparicao;
    public Transform jogador;

    [Header("Tempos (em segundos)")]
    public float tempoVisivel = 2f;
    public float intervaloMinimo = 8f;
    public float intervaloMaximo = 18f;

    [Header("Orientação, Visão e Áudio 3D")]
    public bool virarParaJogadorSeVisivel = true;
    public LayerMask camadasVisao = ~0;
    public float ajusteRotacaoY = 0f;
    public AudioSource fonteSom3D;
    public AudioClip somAparicao;

    private WaitForSeconds esperaVisivel;

    void Start()
    {
        esperaVisivel = new WaitForSeconds(tempoVisivel);

        if (jogador == null)
        {
            GameObject objJogador = GameObject.FindGameObjectWithTag("Player");
            if (objJogador != null) jogador = objJogador.transform;
        }

        if (boneco != null)
        {
            boneco.SetActive(false);
        }

        StartCoroutine(CicloAparicoes());
    }

    IEnumerator CicloAparicoes()
    {
        if (boneco == null || pontosAparicao == null || pontosAparicao.Length == 0)
            yield break;

        while (true)
        {
            yield return new WaitForSeconds(Random.Range(intervaloMinimo, intervaloMaximo));

            Transform pontoEscolhido = pontosAparicao[Random.Range(0, pontosAparicao.Length)];
            boneco.transform.position = pontoEscolhido.position;

            Quaternion rotacaoFinal = pontoEscolhido.rotation;

            if (virarParaJogadorSeVisivel && jogador != null && TemLinhaDeVisao(pontoEscolhido.position))
            {
                Vector3 direcao = jogador.position - boneco.transform.position;
                direcao.y = 0f;
                if (direcao.sqrMagnitude > 0.001f)
                {
                    rotacaoFinal = Quaternion.LookRotation(direcao);
                }
            }

            boneco.transform.rotation = rotacaoFinal * Quaternion.Euler(0f, ajusteRotacaoY, 0f);
            boneco.SetActive(true);

            if (fonteSom3D != null && somAparicao != null)
            {
                fonteSom3D.transform.position = pontoEscolhido.position + Vector3.up * 1.4f;
                fonteSom3D.PlayOneShot(somAparicao);
            }

            yield return esperaVisivel;
            boneco.SetActive(false);
        }
    }

    bool TemLinhaDeVisao(Vector3 posicaoSpawn)
    {
        Vector3 origem = posicaoSpawn + Vector3.up * 1.2f;
        Vector3 destino = jogador.position + Vector3.up * 1.2f;
        Vector3 direcao = destino - origem;
        float distancia = direcao.magnitude;

        if (distancia <= 0.001f) return true;

        if (Physics.Raycast(origem, direcao / distancia, out RaycastHit hit, distancia, camadasVisao, QueryTriggerInteraction.Ignore))
        {
            return hit.transform == jogador || hit.transform.IsChildOf(jogador);
        }
        return true;
    }
}