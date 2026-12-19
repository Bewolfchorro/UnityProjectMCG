using UnityEngine;

public class ZonaSegura : MonoBehaviour
{
    private static int zonasAtivas = 0;
    public static bool JogadorEstaSeguro => zonasAtivas > 0;

    void Start()
    {
        zonasAtivas = 0;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            zonasAtivas++;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            zonasAtivas = Mathf.Max(0, zonasAtivas - 1);
        }
    }
}