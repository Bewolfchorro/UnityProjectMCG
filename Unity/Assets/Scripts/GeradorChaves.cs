using System.Collections.Generic;
using UnityEngine;

public class GeradorChaves : MonoBehaviour
{
    [Header("Configuração de Spawn")]
    public GameObject prefabChave;
    public int quantidadeChaves = 3;
    public Transform[] pontosPossiveis;

    void Start()
    {
        GerarChavesAleatorias();
    }

    void GerarChavesAleatorias()
    {
        if (prefabChave == null || pontosPossiveis == null || pontosPossiveis.Length == 0)
        {
            Debug.LogWarning("GeradorChaves: Falta atribuir o prefab da chave ou os pontos de spawn!");
            return;
        }

        int totalAGerar = Mathf.Min(quantidadeChaves, pontosPossiveis.Length);

        CadeadoSaida.chavesApanhadas = 0;
        CadeadoSaida.totalChavesNecessarias = totalAGerar;

        List<Transform> pontosDisponiveis = new List<Transform>(pontosPossiveis);

        for (int i = 0; i < totalAGerar; i++)
        {
            int indiceSorteado = Random.Range(0, pontosDisponiveis.Count);
            Transform pontoEscolhido = pontosDisponiveis[indiceSorteado];

            Instantiate(prefabChave, pontoEscolhido.position, pontoEscolhido.rotation);

            pontosDisponiveis.RemoveAt(indiceSorteado);
        }
    }
}