using UnityEngine;

// Queijo envenenado: parece um queijo, mas não conta para os 5
// e deixa a Migalha verde e lenta durante uns segundos.
// Põe este script num cubo (GameObject > 3D Object > Cube).
[RequireComponent(typeof(BoxCollider))]
[RequireComponent(typeof(QueijoVisual))]
public class QueijoEnvenenado : MonoBehaviour
{
    public float velocidadeRotacao = 50f;
    [Tooltip("Quantos segundos dura o efeito")]
    public float duracao = 6f;
    [Tooltip("0.4 = a Migalha fica com 40% da velocidade")]
    [Range(0.1f, 1f)] public float multiplicadorVelocidade = 0.4f;
    public string mensagem = "Queijo envenenado! Estás mais lenta...";

    // Corre quando adicionas o script no Inspector
    void Reset()
    {
        GetComponent<BoxCollider>().isTrigger = true;
        QueijoVisual visual = GetComponent<QueijoVisual>();
        visual.envenenado = true;
        visual.Atualizar();
    }

    void Awake()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    void Update()
    {
        // Roda devagar, tal como os queijos verdadeiros
        transform.Rotate(0f, velocidadeRotacao * Time.deltaTime, 0f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        Envenenamento efeito = other.GetComponent<Envenenamento>();
        if (efeito == null) efeito = other.gameObject.AddComponent<Envenenamento>();
        efeito.Envenenar(duracao, multiplicadorVelocidade, mensagem);

        Destroy(gameObject);
    }
}
