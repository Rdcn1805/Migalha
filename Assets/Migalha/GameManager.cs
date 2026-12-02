using UnityEngine;
using TMPro; // Necessário para mexer no TextMeshPro

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Progresso do Nível")]
    public int queijosRecolhidos = 0;
    public int totalQueijos = 5;

    [Header("Interface (UI)")]
    public TextMeshProUGUI textoQueijos;

    [Header("Recomeço (armadilhas)")]
    [Tooltip("A Migalha. Se ficar vazio, é procurado o objeto com a tag Player.")]
    public Transform jogador;

    // Avisa outros scripts (ex.: SaidaCano) quando o último queijo é apanhado
    public event System.Action AoApanharTodos;

    public bool TemTodosQueijos => queijosRecolhidos >= totalQueijos;
    public int QueijosEmFalta => Mathf.Max(0, totalQueijos - queijosRecolhidos);

    Vector3 posicaoInicial;
    Quaternion rotacaoInicial;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        AtualizarUI();

        if (jogador == null)
        {
            GameObject p = GameObject.FindWithTag("Player");
            if (p != null) jogador = p.transform;
        }

        // Guarda onde a Migalha começa o nível
        if (jogador != null)
        {
            posicaoInicial = jogador.position;
            rotacaoInicial = jogador.rotation;
        }
    }

    public void AdicionarQueijo()
    {
        queijosRecolhidos++;
        AtualizarUI();

        if (queijosRecolhidos == totalQueijos)
        {
            AoApanharTodos?.Invoke();
        }
    }

    // Põe a Migalha de volta no início do nível (usado pelas ratoeiras)
    public void VoltarAoInicio()
    {
        if (jogador == null) return;

        // O CharacterController tem de estar desligado para podermos teletransportar
        CharacterController cc = jogador.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        jogador.SetPositionAndRotation(posicaoInicial, rotacaoInicial);
        if (cc != null) cc.enabled = true;
    }

    void AtualizarUI()
    {
        if (textoQueijos != null)
        {
            textoQueijos.text = "Queijos: " + queijosRecolhidos + " / " + totalQueijos;
        }
    }
}
