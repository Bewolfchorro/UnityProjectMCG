using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CadeadoSaida : MonoBehaviour
{
    public static int chavesApanhadas = 0;
    public static int totalChavesNecessarias = 3;
    public static event System.Action OnChavesAlteradas;

    public static void AdicionarChave()
    {
        chavesApanhadas++;
        OnChavesAlteradas?.Invoke();
    }

    [Header("Configuração da Saída")]
    public GameObject jogador;
    public int chavesParaAbrir = 3;
    public Transform portaSaida1;
    public Transform portaSaida2;
    public AudioClip somDestrancar;

    [Header("Sequência de Vitória (10s Câmara + 11s Fade e Créditos)")]
    public Camera camaraJogador;
    public Camera camaraVitoria;
    public AudioSource musicaVitoria;
    public float duracaoAnimacaoZoomOut = 10f;
    public Image painelFade;
    public float duracaoFade = 11f;
    public GameObject painelVitoria;
    public GameObject hudParaEsconder;

    [Header("Créditos e Botões Finais")]
    public RectTransform textoCreditos;
    public GameObject botoesFim;

    private bool destrancado = false;

    void Awake()
    {
        chavesApanhadas = 0;
        totalChavesNecessarias = chavesParaAbrir;
    }

    void Start()
    {
        if (jogador == null)
        {
            GameObject objJogador = GameObject.FindGameObjectWithTag("Player");
            if (objJogador != null) jogador = objJogador.transform.root.gameObject;
        }

        if (camaraJogador == null) camaraJogador = Camera.main;
        if (camaraVitoria != null) camaraVitoria.gameObject.SetActive(false);
        if (painelVitoria != null) painelVitoria.SetActive(false);
        if (botoesFim != null) botoesFim.SetActive(false);

        if (painelFade != null)
        {
            DefinirAlphaFade(0f);
            painelFade.gameObject.SetActive(false);
        }
    }

    public void TentarAbrir()
    {
        if (destrancado) return;

        if (chavesApanhadas >= totalChavesNecessarias)
        {
            destrancado = true;
            StartCoroutine(SequenciaVitoria());
        }
    }

    IEnumerator SequenciaVitoria()
    {
        PerseguidorIA perseguidor = FindFirstObjectByType<PerseguidorIA>();
        if (perseguidor != null) perseguidor.gameObject.SetActive(false);

        foreach (SonsAleatorios s in FindObjectsByType<SonsAleatorios>(FindObjectsSortMode.None))
            s.gameObject.SetActive(false);

        foreach (AparicaoAleatoria a in FindObjectsByType<AparicaoAleatoria>(FindObjectsSortMode.None))
            a.gameObject.SetActive(false);

        foreach (AudioSource fonte in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
        {
            if (fonte != musicaVitoria)
            {
                fonte.Stop();
                fonte.enabled = false;
            }
        }

        if (hudParaEsconder != null) hudParaEsconder.SetActive(false);

        if (somDestrancar != null)
        {
            AudioSource.PlayClipAtPoint(somDestrancar, transform.position);
        }

        if (portaSaida1 != null) portaSaida1.localRotation = Quaternion.Euler(0f, 90f, 0f);
        if (portaSaida2 != null) portaSaida2.localRotation = Quaternion.Euler(0f, -90f, 0f);

        foreach (Renderer r in GetComponentsInChildren<Renderer>()) r.enabled = false;
        foreach (Collider c in GetComponentsInChildren<Collider>()) c.enabled = false;

        if (camaraVitoria != null) camaraVitoria.gameObject.SetActive(true);

        if (jogador != null)
            jogador.SetActive(false);
        else if (camaraJogador != null)
            camaraJogador.gameObject.SetActive(false);

        if (musicaVitoria != null) musicaVitoria.Play();

        yield return new WaitForSeconds(duracaoAnimacaoZoomOut);

        yield return StartCoroutine(AnimarFadeECreditos(duracaoFade));
    }

    IEnumerator AnimarFadeECreditos(float duracao)
    {
        if (painelFade != null)
        {
            DefinirAlphaFade(0f);
            painelFade.gameObject.SetActive(true);
        }

        if (painelVitoria != null)
        {
            Image fundoVitoria = painelVitoria.GetComponent<Image>();
            if (fundoVitoria != null) fundoVitoria.enabled = false;
            painelVitoria.SetActive(true);
        }

        if (botoesFim != null) botoesFim.SetActive(false);

        float inicioY = 0f;
        float fimY = 0f;

        if (textoCreditos != null && painelVitoria != null)
        {
            textoCreditos.gameObject.SetActive(true);
            textoCreditos.anchorMin = new Vector2(0.5f, 0.5f);
            textoCreditos.anchorMax = new Vector2(0.5f, 0.5f);
            textoCreditos.pivot = new Vector2(0.5f, 0.5f);

            Canvas.ForceUpdateCanvases();
            RectTransform rectPainel = painelVitoria.GetComponent<RectTransform>();
            float metadePainel = rectPainel.rect.height * 0.5f;
            float alturaRealTexto = Mathf.Max(textoCreditos.rect.height, LayoutUtility.GetPreferredHeight(textoCreditos));
            float metadeTexto = alturaRealTexto * 0.5f;

            inicioY = -(metadePainel + metadeTexto + 50f);
            fimY = metadePainel + metadeTexto + 100f;

            textoCreditos.anchoredPosition = new Vector2(0f, inicioY);
        }

        float tempo = 0f;
        while (tempo < duracao)
        {
            tempo += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(tempo / duracao);

            if (painelFade != null)
            {
                DefinirAlphaFade(Mathf.Lerp(0f, 1f, t));
            }

            if (textoCreditos != null)
            {
                float novoY = Mathf.Lerp(inicioY, fimY, t);
                textoCreditos.anchoredPosition = new Vector2(0f, novoY);
            }

            yield return null;
        }

        if (painelFade != null) DefinirAlphaFade(1f);
        if (textoCreditos != null) textoCreditos.gameObject.SetActive(false);

        if (botoesFim != null) botoesFim.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    void DefinirAlphaFade(float alpha)
    {
        Color c = painelFade.color;
        c.a = alpha;
        painelFade.color = c;
    }
}