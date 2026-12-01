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
    }

    void AtualizarUI()
    {
        if (textoQueijos != null)
        {
            textoQueijos.text = "Queijos: " + queijosRecolhidos + " / " + totalQueijos;
        }
    }
}