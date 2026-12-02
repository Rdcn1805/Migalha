using UnityEngine;

// Liga as animações do modelo do rato ao movimento da Migalha.
// Põe este script no objeto "Migalha" (o mesmo que tem o PlayerMovement)
// e o modelo do rato como filho dele.
[RequireComponent(typeof(CharacterController))]
public class MigalhaAnimacao : MonoBehaviour
{
    [Tooltip("Animator do modelo do rato. Se ficar vazio, é procurado nos filhos.")]
    public Animator animador;

    [Tooltip("Esconde a cápsula cinzenta, para só se ver o rato")]
    public bool esconderCapsula = true;

    [Tooltip("Quão depressa a animação acompanha as mudanças de velocidade")]
    public float suavizacao = 10f;

    CharacterController controller;
    Vector3 posicaoAnterior;
    float velocidadeAnimacao;
    bool estavaNoChao = true;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        posicaoAnterior = transform.position;

        if (animador == null) animador = GetComponentInChildren<Animator>();

        // O movimento é feito pelo PlayerMovement, não pela animação
        if (animador != null) animador.applyRootMotion = false;

        if (esconderCapsula)
        {
            MeshRenderer capsula = GetComponent<MeshRenderer>();
            if (capsula != null) capsula.enabled = false;
        }
    }

    // LateUpdate corre depois do PlayerMovement ter mexido a Migalha neste frame
    void LateUpdate()
    {
        if (animador == null || Time.deltaTime <= 0f) return;

        // Mede quanto a Migalha andou desde o último frame
        Vector3 deslocamento = transform.position - posicaoAnterior;
        posicaoAnterior = transform.position;

        float velocidadeVertical = deslocamento.y / Time.deltaTime;
        deslocamento.y = 0f;
        float velocidadeHorizontal = deslocamento.magnitude / Time.deltaTime;

        // Se a Migalha foi teletransportada (ex.: ratoeira), ignora esse salto
        if (velocidadeHorizontal > 50f)
        {
            velocidadeHorizontal = 0f;
            velocidadeVertical = 0f;
        }

        // 0 = parado, ~5 = a andar, ~10 = a correr (Shift)
        velocidadeAnimacao = Mathf.Lerp(velocidadeAnimacao, velocidadeHorizontal, suavizacao * Time.deltaTime);
        animador.SetFloat("Speed", velocidadeAnimacao);

        // Saltou: estava no chão e agora está a subir
        bool noChao = controller.enabled && controller.isGrounded;
        if (estavaNoChao && !noChao && velocidadeVertical > 0.5f)
        {
            animador.SetTrigger("Jump");
        }
        estavaNoChao = noChao;
    }
}
