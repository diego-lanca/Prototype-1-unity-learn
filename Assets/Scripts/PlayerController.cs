using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // Controle de movimento e velocidade do veículo
    public float speed = 5.0f;
    public float turnSpeed;

    // InputAction para capturar o movimento do jogador exposto no Inspector para atribuição
    public InputAction moveAction;

    // Variável para armazenar o valor do movimento do jogador (x: esquerda/direita, y: frente/trás)
    private Vector2 moveInput;

    private void OnEnable()
    {
        // Habilita o moveAction para começar a ler os valores de entrada.
        moveAction.Enable();
    }

    void Start()
    {
        
    }

    void Update()
    {
        // Lê o Vector2 do movimento do jogador a partir do InputAction (x: horizontal, y: vertical)
        moveInput = moveAction.ReadValue<Vector2>();

        // Mover veículo pra frente
        transform.Translate(speed * moveInput.y * Time.deltaTime * Vector3.forward);

        // Mover para os lados
        transform.Rotate(turnSpeed * moveInput.x * Time.deltaTime * Vector3.up);
        //transform.Translate(turnSpeed * moveInput.x * Time.deltaTime * Vector3.right);
    }
}
