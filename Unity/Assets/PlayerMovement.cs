using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float velocidade = 5f;
    public float sensibilidadeRato = 0.15f;
    public Transform cameraJogador;

    private CharacterController controller;
    private float rotacaoVertical = 0f;
    private float velocidadeVertical = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (Keyboard.current == null || Mouse.current == null) return;

        // Rotação da câmara com o rato
        Vector2 deltaRato = Mouse.current.delta.ReadValue();
        float ratoX = deltaRato.x * sensibilidadeRato;
        float ratoY = deltaRato.y * sensibilidadeRato;

        rotacaoVertical -= ratoY;
        rotacaoVertical = Mathf.Clamp(rotacaoVertical, -85f, 85f);

        cameraJogador.localRotation = Quaternion.Euler(rotacaoVertical, 0f, 0f);
        transform.Rotate(Vector3.up * ratoX);

        // Movimento no plano (WASD ou Setas)
        float moverX = 0f;
        float moverZ = 0f;

        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moverX -= 1f;
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moverX += 1f;
        if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) moverZ += 1f;
        if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) moverZ -= 1f;

        Vector3 direcao = (transform.right * moverX + transform.forward * moverZ).normalized;
        controller.Move(direcao * velocidade * Time.deltaTime);

        // Gravidade para manter o jogador assente no chão
        if (controller.isGrounded && velocidadeVertical < 0)
            velocidadeVertical = -2f;

        velocidadeVertical += -9.81f * Time.deltaTime;
        controller.Move(Vector3.up * velocidadeVertical * Time.deltaTime);
    }
}