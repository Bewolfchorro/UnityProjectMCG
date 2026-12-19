using UnityEngine;

public class BotaoPorta : MonoBehaviour
{
    public PortaControlador portaAlvo;
    private AudioSource somBotao;

    void Start()
    {
        somBotao = GetComponent<AudioSource>();
    }

    public void Interagir()
    {
        if (somBotao != null)
            somBotao.Play();

        if (portaAlvo != null)
            portaAlvo.AlternarPorta();
    }
}