using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movimento")]
    public float velocidadeNormal = 5f;
    public float velocidadeSprint = 10f;
    public float velocidadeTrepar = 3f;
    public float alturaSalto = 1.5f;
    public float gravidade = -15f;

    [Header("Energia (Stamina)")]
    public float staminaMaxima = 100f;
    public float staminaAtual;
    public float custoStamina = 20f;
    public float recargaStamina = 15f;

    [Header("Câmara")]
    public Transform camaraTransform;
    public float tempoSuavizacaoRotacao = 0.1f;

    private CharacterController controller;
    private Vector3 velocidadeY;
    private bool noChao;
    private float velocidadeSuavizacao;
    private bool aTrepar = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        staminaAtual = staminaMaxima;
    }

    void Update()
    {
        noChao = controller.isGrounded;

        // 1. Detetar superfície para trepar
        RaycastHit hit;
        // Lança um raio invisível da frente do rato a 0.6 unidades de distância
        if (Physics.Raycast(transform.position, transform.forward, out hit, 0.6f))
        {
            if (hit.collider.CompareTag("Escalavel"))
            {
                aTrepar = true;
            }
            else
            {
                aTrepar = false;
            }
        }
        else
        {
            aTrepar = false;
        }

        // 2. Movimento de Trepar
        if (aTrepar)
        {
            float vertical = Input.GetAxisRaw("Vertical");
            float horizontal = Input.GetAxisRaw("Horizontal");

            // Move para cima/baixo e para os lados ao longo da parede
            Vector3 movimentoTrepar = (transform.up * vertical + transform.right * horizontal).normalized;
            controller.Move(movimentoTrepar * velocidadeTrepar * Time.deltaTime);

            velocidadeY.y = 0f; // Anula a gravidade

            // Saltar para fora da parede
            if (Input.GetButtonDown("Jump"))
            {
                velocidadeY.y = Mathf.Sqrt(alturaSalto * -2f * gravidade);
                aTrepar = false;
                controller.Move(-transform.forward * 2f * Time.deltaTime); // Empurra para trás
            }
            return; // Impede que o código de caminhar normal seja executado
        }

        // 3. Manter o rato no chão
        if (noChao && velocidadeY.y < 0)
        {
            velocidadeY.y = -2f;
        }

        // 4. Sistema de Sprint e Stamina
        float velocidadeAtual = velocidadeNormal;
        bool aCorrer = Input.GetKey(KeyCode.LeftShift) && staminaAtual > 0;

        if (aCorrer)
        {
            velocidadeAtual = velocidadeSprint;
            staminaAtual -= custoStamina * Time.deltaTime;
        }
        else if (staminaAtual < staminaMaxima)
        {
            staminaAtual += recargaStamina * Time.deltaTime;
        }
        staminaAtual = Mathf.Clamp(staminaAtual, 0, staminaMaxima);

        // 5. Movimento Normal
        float movHorizontal = Input.GetAxisRaw("Horizontal");
        float movVertical = Input.GetAxisRaw("Vertical");
        Vector3 direcao = new Vector3(movHorizontal, 0f, movVertical).normalized;

        if (direcao.magnitude >= 0.1f)
        {
            float anguloAlvo = Mathf.Atan2(direcao.x, direcao.z) * Mathf.Rad2Deg + camaraTransform.eulerAngles.y;
            float angulo = Mathf.SmoothDampAngle(transform.eulerAngles.y, anguloAlvo, ref velocidadeSuavizacao, tempoSuavizacaoRotacao);
            transform.rotation = Quaternion.Euler(0f, angulo, 0f);

            Vector3 direcaoMovimento = Quaternion.Euler(0f, anguloAlvo, 0f) * Vector3.forward;
            controller.Move(direcaoMovimento.normalized * velocidadeAtual * Time.deltaTime);
        }

        // 6. Salto Normal e Gravidade
        if (Input.GetButtonDown("Jump") && noChao)
        {
            velocidadeY.y = Mathf.Sqrt(alturaSalto * -2f * gravidade);
        }

        velocidadeY.y += gravidade * Time.deltaTime;
        controller.Move(velocidadeY * Time.deltaTime);
    }
}