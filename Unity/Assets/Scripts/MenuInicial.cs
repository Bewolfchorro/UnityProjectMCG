using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuInicial : MonoBehaviour
{
    [Header("Configuração de Cenas")]
    public string nomeCenaJogo = "SampleScene";

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void IniciarJogo()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        SceneManager.LoadScene(nomeCenaJogo);
    }

    public void SairJogo()
    {
        Debug.Log("A sair do jogo...");
        Application.Quit();
    }
}