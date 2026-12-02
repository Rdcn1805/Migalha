using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

// Efeito do queijo envenenado. É adicionado sozinho à Migalha quando ela
// come um queijo envenenado — não precisas de o pôr em nenhum objeto.
public class Envenenamento : MonoBehaviour
{
    static readonly Color corVeneno = new Color(0.35f, 0.85f, 0.25f);

    PlayerMovement movimento;
    float velocidadeNormalOriginal, velocidadeSprintOriginal;
    bool ativo = false;
    Coroutine rotina;

    readonly List<Material> materiaisPintados = new List<Material>();
    readonly List<Color> coresOriginais = new List<Color>();

    public void Envenenar(float duracao, float multiplicador, string mensagem)
    {
        movimento = GetComponent<PlayerMovement>();
        if (movimento == null) return;

        // Guarda as velocidades normais só da primeira vez
        if (!ativo)
        {
            velocidadeNormalOriginal = movimento.velocidadeNormal;
            velocidadeSprintOriginal = movimento.velocidadeSprint;
            PintarDeVerde();
            ativo = true;
        }

        movimento.velocidadeNormal = velocidadeNormalOriginal * multiplicador;
        movimento.velocidadeSprint = velocidadeSprintOriginal * multiplicador;

        // Se comer outro queijo envenenado, o tempo recomeça
        if (rotina != null) StopCoroutine(rotina);
        rotina = StartCoroutine(Efeito(duracao, mensagem));
    }

    IEnumerator Efeito(float duracao, string mensagem)
    {
        TextMeshProUGUI aviso = ProcurarAviso();
        if (aviso != null) aviso.text = mensagem;

        yield return new WaitForSeconds(duracao);

        // Passou o efeito
        movimento.velocidadeNormal = velocidadeNormalOriginal;
        movimento.velocidadeSprint = velocidadeSprintOriginal;
        ReporCores();
        ativo = false;

        if (aviso != null && aviso.text == mensagem) aviso.text = "";
        rotina = null;
    }

    void PintarDeVerde()
    {
        materiaisPintados.Clear();
        coresOriginais.Clear();

        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            if (!r.enabled) continue; // ignora a cápsula escondida
            foreach (Material m in r.materials) // .materials cria cópias, não estraga os originais
            {
                if (!m.HasProperty("_BaseColor")) continue;
                materiaisPintados.Add(m);
                coresOriginais.Add(m.GetColor("_BaseColor"));
                m.SetColor("_BaseColor", Color.Lerp(m.GetColor("_BaseColor"), corVeneno, 0.6f));
            }
        }
    }

    void ReporCores()
    {
        for (int i = 0; i < materiaisPintados.Count; i++)
        {
            if (materiaisPintados[i] != null) materiaisPintados[i].SetColor("_BaseColor", coresOriginais[i]);
        }
    }

    static TextMeshProUGUI ProcurarAviso()
    {
        GameObject go = GameObject.Find("TextoAviso");
        return go != null ? go.GetComponent<TextMeshProUGUI>() : null;
    }
}
