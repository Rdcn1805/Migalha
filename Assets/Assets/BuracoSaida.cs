using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // Para controlar o texto no ecrã
using System.Collections;

public class BuracoSaida : MonoBehaviour
{
    [Tooltip("Nome da cena do Nível 2 quando a criares")]
    public string nomeProximaCena = "";

    [Header("Mensagem no Ecrã")]
    public TextMeshProUGUI textoAviso;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (GameManager.instance.queijosRecolhidos >= GameManager.instance.totalQueijos)
            {
                if (textoAviso != null)
                    textoAviso.text = "Nível Concluído!";

                if (!string.IsNullOrEmpty(nomeProximaCena))
                {
                    SceneManager.LoadScene(nomeProximaCena);
                }
            }
            else
            {
                // Mostra a mensagem no ecrã durante 3 segundos
                if (textoAviso != null)
                {
                    StopAllCoroutines();
                    StartCoroutine(MostrarAviso("Só podes passar depois de apanhares os 5 queijos!"));
                }
            }
        }
    }

    IEnumerator MostrarAviso(string mensagem)
    {
        textoAviso.text = mensagem;
        yield return new WaitForSeconds(3f);
        textoAviso.text = ""; // Limpa a mensagem após 3 segundos
    }
}