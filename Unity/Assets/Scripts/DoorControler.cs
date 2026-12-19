using UnityEngine;

public class PortaControlador : MonoBehaviour
{
    [Header("Áudio da Porta")]
    public AudioClip somAbrir;
    public AudioClip somFechar;

    private static readonly int EstaAbertaHash = Animator.StringToHash("EstaAberta");

    private Animator anim;
    private AudioSource somPorta;
    private bool estaAberta = false;

    void Start()
    {
        anim = GetComponent<Animator>();
        somPorta = GetComponent<AudioSource>();
    }

    public void AlternarPorta()
    {
        if (estaAberta)
            FecharPorta();
        else
            AbrirPorta();
    }

    public void AbrirPorta()
    {
        if (estaAberta) return;

        estaAberta = true;
        if (anim != null) anim.SetBool(EstaAbertaHash, true);

        if (somPorta != null && somAbrir != null)
            somPorta.PlayOneShot(somAbrir);
    }

    public void FecharPorta()
    {
        if (!estaAberta) return;

        estaAberta = false;
        if (anim != null) anim.SetBool(EstaAbertaHash, false);

        if (somPorta != null && somFechar != null)
            somPorta.PlayOneShot(somFechar);
    }
}