using UnityEngine;
using TMPro;

public class HUDChaves : MonoBehaviour
{
    public TMP_Text textoChaves;
    public Color corIncompleto = Color.white;
    public Color corCompleto = Color.green;

    void OnEnable()
    {
        CadeadoSaida.OnChavesAlteradas += AtualizarHUD;
        AtualizarHUD();
    }

    void OnDisable()
    {
        CadeadoSaida.OnChavesAlteradas -= AtualizarHUD;
    }

    void AtualizarHUD()
    {
        if (textoChaves == null) return;

        int apanhadas = CadeadoSaida.chavesApanhadas;
        int total = CadeadoSaida.totalChavesNecessarias;

        textoChaves.text = $"{apanhadas}/{total}";
        textoChaves.color = (apanhadas >= total && total > 0) ? corCompleto : corIncompleto;
    }
}