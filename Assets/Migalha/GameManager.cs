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

    // Avisa outros scripts (ex.: SaidaCano) quando o último queijo é apanhado
    public event System.Action AoApanharTodos;

    public bool TemTodosQueijos => queijosRecolhidos >= totalQueijos;
    public int QueijosEmFalta => Mathf.Max(0, totalQueijos - queijosRecolhidos);

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        AtualizarUI();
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

    void AtualizarUI()
    {
        if (textoQueijos != null)
        {
            textoQueijos.text = "Queijos: " + queijosRecolhidos + " / " + totalQueijos;
        }
    }
}
