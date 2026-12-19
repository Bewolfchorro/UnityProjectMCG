using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Video;

[RequireComponent(typeof(NavMeshAgent))]
public class PerseguidorIA : MonoBehaviour
{
    [Header("Alvo e Patrulha")]
    public Transform jogador;
    public Transform[] pontosPatrulha;

    [Header("Velocidades")]
    public float velocidadePatrulha = 2.6f;
    public float velocidadePerseguicao = 5.2f;

    [Header("Visão (Raycasting) e Captura")]
    public float distanciaVisao = 16f;
    [Range(30f, 360f)]
    public float anguloVisao = 140f;
    public float distanciaApanhar = 1.5f;
    public float tempoMemoria = 3f;

    [Header("Áudio (Passos e Música)")]
    public AudioSource musicaPerseguicao;
    public AudioSource somAmbiente;
    public AudioSource fontePassos;
    public AudioClip[] sonsPassos;
    public float intervaloPassoPatrulha = 0.65f;
    public float intervaloPassoPerseguicao = 0.35f;

    [Header("Vídeo Jumpscare e Game Over")]
    public VideoPlayer videoJumpscare;
    public GameObject painelGameOver;

    private NavMeshAgent agente;
    private Animator anim;

    private int indicePatrulha = 0;
    private bool aPerseguir = false;
    private float contadorMemoria = 0f;
    private float tempoNoDestinoAtual = 0f;
    private float tempoParado = 0f;
    private float contadorPassos = 0f;
    private bool jogoTerminado = false;

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        anim = GetComponentInChildren<Animator>();

        if (jogador == null)
        {
            GameObject objJogador = GameObject.FindGameObjectWithTag("Player");
            if (objJogador != null) jogador = objJogador.transform;
        }

        if (videoJumpscare != null) videoJumpscare.gameObject.SetActive(false);
        if (painelGameOver != null) painelGameOver.SetActive(false);

        IrParaProximoPonto();
    }

    void Update()
    {
        if (jogoTerminado || jogador == null) return;

        if (ConsegueVerJogador())
        {
            if (!aPerseguir) IniciarPerseguicao();
            contadorMemoria = tempoMemoria;
        }
        else if (aPerseguir)
        {
            contadorMemoria -= Time.deltaTime;
            if (contadorMemoria <= 0f) PararPerseguicao();
        }

        if (aPerseguir)
        {
            agente.SetDestination(jogador.position);

            if (agente.velocity.magnitude < 0.15f)
            {
                tempoParado += Time.deltaTime;
            }
            else
            {
                tempoParado = 0f;
            }

            float distanciaAtual = Vector3.Distance(transform.position, jogador.position);
            if (distanciaAtual <= distanciaApanhar)
            {
                StartCoroutine(SequenciaGameOver());
            }
        }
        else
        {
            tempoParado = 0f;
            Patrulhar();
        }

        AtualizarAnimacoes();
        AtualizarSomPassos();
    }

    IEnumerator SequenciaGameOver()
    {
        jogoTerminado = true;
        agente.isStopped = true;
        agente.velocity = Vector3.zero;

        CharacterController cc = jogador.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        if (musicaPerseguicao != null && musicaPerseguicao.isPlaying) musicaPerseguicao.Stop();
        if (somAmbiente != null && somAmbiente.isPlaying) somAmbiente.Stop();

        if (videoJumpscare != null && videoJumpscare.clip != null)
        {
            videoJumpscare.gameObject.SetActive(true);
            videoJumpscare.Prepare();

            while (!videoJumpscare.isPrepared)
            {
                yield return null;
            }

            videoJumpscare.Play();
            yield return null;

            while (videoJumpscare.isPlaying)
            {
                yield return null;
            }

            videoJumpscare.gameObject.SetActive(false);
        }

        if (painelGameOver != null) painelGameOver.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }

    void AtualizarSomPassos()
    {
        if (fontePassos == null) return;

        if (sonsPassos != null && sonsPassos.Length > 0)
        {
            if (agente.velocity.magnitude > 0.2f)
            {
                contadorPassos -= Time.deltaTime;
                if (contadorPassos <= 0f)
                {
                    AudioClip clipEscolhido = sonsPassos[Random.Range(0, sonsPassos.Length)];
                    fontePassos.pitch = Random.Range(0.92f, 1.08f);
                    fontePassos.PlayOneShot(clipEscolhido);

                    contadorPassos = aPerseguir ? intervaloPassoPerseguicao : intervaloPassoPatrulha;
                }
            }
            else
            {
                contadorPassos = 0.1f;
            }
        }
        else if (fontePassos.clip != null)
        {
            if (agente.velocity.magnitude > 0.2f)
            {
                fontePassos.pitch = aPerseguir ? 1.65f : 1.0f;
                if (!fontePassos.isPlaying) fontePassos.Play();
            }
            else if (fontePassos.isPlaying)
            {
                fontePassos.Pause();
            }
        }
    }

    bool ConsegueVerJogador()
    {
        Vector3 origemOlhos = transform.position + Vector3.up * 1.4f;
        Vector3 alvoPeito = jogador.position + Vector3.up * 1.0f;
        Vector3 direcao = alvoPeito - origemOlhos;
        float distancia = direcao.magnitude;

        if (distancia > distanciaVisao) return false;

        float angulo = Vector3.Angle(transform.forward, direcao.normalized);
        if (angulo > anguloVisao * 0.5f) return false;

        if (Physics.Raycast(origemOlhos, direcao.normalized, out RaycastHit acerto, distanciaVisao, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            if (acerto.transform == jogador || acerto.transform.IsChildOf(jogador))
            {
                Debug.DrawRay(origemOlhos, direcao.normalized * acerto.distance, Color.red);
                return true;
            }
            else
            {
                Debug.DrawRay(origemOlhos, direcao.normalized * acerto.distance, Color.yellow);
            }
        }

        return false;
    }

    void IniciarPerseguicao()
    {
        aPerseguir = true;
        tempoParado = 0f;
        agente.speed = velocidadePerseguicao;

        if (musicaPerseguicao != null)
        {
            musicaPerseguicao.Stop();
            musicaPerseguicao.time = 0f;
            musicaPerseguicao.Play();
        }
    }

    void PararPerseguicao()
    {
        aPerseguir = false;
        tempoParado = 0f;
        agente.speed = velocidadePatrulha;

        if (musicaPerseguicao != null && musicaPerseguicao.isPlaying)
        {
            musicaPerseguicao.Stop();
        }

        IrParaProximoPonto();
    }

    void Patrulhar()
    {
        if (pontosPatrulha.Length == 0) return;

        tempoNoDestinoAtual += Time.deltaTime;

        if (tempoNoDestinoAtual > 0.5f && !agente.pathPending && agente.hasPath && agente.remainingDistance <= 0.7f)
        {
            IrParaProximoPonto();
        }
    }

    void IrParaProximoPonto()
    {
        if (pontosPatrulha.Length == 0) return;

        tempoNoDestinoAtual = 0f;
        agente.speed = velocidadePatrulha;

        Vector3 destino = pontosPatrulha[indicePatrulha].position;

        if (NavMesh.SamplePosition(destino, out NavMeshHit hit, 5f, NavMesh.AllAreas))
        {
            destino = hit.position;
        }

        agente.SetDestination(destino);
        indicePatrulha = (indicePatrulha + 1) % pontosPatrulha.Length;
    }

    void AtualizarAnimacoes()
    {
        if (anim == null) return;

        bool paradoNaPerseguicao = aPerseguir && (tempoParado >= 0.5f);
        anim.SetBool("APerseguir", aPerseguir);
        anim.SetBool("ParadoNaPerseguicao", paradoNaPerseguicao);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position + Vector3.up * 1.4f, distanciaVisao);
    }
}