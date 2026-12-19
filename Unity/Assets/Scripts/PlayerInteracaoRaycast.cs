using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class PlayerInteracaoRaycast : MonoBehaviour
{
    public float distanciaInteracao = 3.5f;

    [Header("Crosshair UI (Opcional)")]
    public Image crosshairImagem;
    public Color corNormal = new Color(1f, 1f, 1f, 0.7f);
    public Color corInteragir = Color.green;

    void Update()
    {
        Ray raio = new Ray(transform.position, transform.forward);
        RaycastHit acerto;
        bool olhandoParaInterativo = false;

        if (Physics.Raycast(raio, out acerto, distanciaInteracao))
        {
            BotaoPorta botao = acerto.collider.GetComponentInParent<BotaoPorta>();
            CadeadoSaida cadeado = acerto.collider.GetComponentInParent<CadeadoSaida>();
            NarizEasterEgg nariz = acerto.collider.GetComponentInParent<NarizEasterEgg>();

            if (botao != null || cadeado != null)
            {
                olhandoParaInterativo = true;
            }

            bool carregouInteragir = (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) ||
                                     (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame);

            if (carregouInteragir)
            {
                if (botao != null) botao.Interagir();
                else if (cadeado != null) cadeado.TentarAbrir();
                else if (nariz != null) nariz.TocarSom();
            }
        }

        if (crosshairImagem != null)
        {
            crosshairImagem.color = olhandoParaInterativo ? corInteragir : corNormal;
            crosshairImagem.transform.localScale = olhandoParaInterativo ? Vector3.one * 1.4f : Vector3.one;
        }
    }
}