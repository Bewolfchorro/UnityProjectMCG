using UnityEngine;
using UnityEngine.SceneManagement;

public class GestorMenuFim : MonoBehaviour
{
    [Header("Áudio do Menu de Fim")]
    [Tooltip("Arrasta para aqui o PainelGameOver (que tem a música) para não ser silenciado.")]
    public AudioSource musicaMenuFim;

    public void SilenciarOutrosSons()
    {
        foreach (SonsAleatorios s in FindObjectsByType<SonsAleatorios>(FindObjectsSortMode.None))
            s.enabled = false;

        foreach (AparicaoAleatoria a in FindObjectsByType<AparicaoAleatoria>(FindObjectsSortMode.None))
            a.enabled = false;

        foreach (AudioSource fonte in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
        {
            if (fonte != musicaMenuFim)
            {
                fonte.Stop();
                fonte.enabled = false;
            }
        }
    }

    public void ReiniciarJogo()
    {
        SilenciarOutrosSons();
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void VoltarMenuInicial()
    {
        SilenciarOutrosSons();
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene("MenuInicial");
    }
}