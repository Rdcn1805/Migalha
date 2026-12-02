using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Menu "Migalha" na barra de cima do Unity, com atalhos para montar níveis.
// (Este ficheiro tem de estar numa pasta chamada "Editor".)
public static class MenuMigalha
{
    [MenuItem("Migalha/Pôr ratoeira e queijo envenenado perto da Migalha")]
    static void PorArmadilhasDemo()
    {
        GameObject jogador = GameObject.FindWithTag("Player");
        Vector3 inicio = jogador != null ? jogador.transform.position : Vector3.zero;

        // Ratoeira 2 unidades à direita da Migalha, no chão
        Vector3 posRatoeira = NoChao(inicio + new Vector3(2f, 0f, 0f));
        GameObject ratoeira = new GameObject("Ratoeira");
        Undo.RegisterCreatedObjectUndo(ratoeira, "Pôr ratoeira");
        ratoeira.transform.position = posRatoeira;
        ratoeira.AddComponent<Ratoeira>();

        // Queijo envenenado 2 unidades à esquerda da Migalha
        Vector3 posQueijo = NoChao(inicio + new Vector3(-2f, 0f, 1f)) + new Vector3(0f, 0.15f, 0f);
        GameObject queijo = GameObject.CreatePrimitive(PrimitiveType.Cube);
        Undo.RegisterCreatedObjectUndo(queijo, "Pôr queijo envenenado");
        queijo.name = "QueijoEnvenenado";
        queijo.transform.position = posQueijo;
        queijo.transform.localScale = Vector3.one * 0.3f;
        queijo.AddComponent<QueijoEnvenenado>();
        queijo.GetComponent<BoxCollider>().isTrigger = true;
        QueijoVisual visual = queijo.GetComponent<QueijoVisual>();
        visual.envenenado = true;
        visual.Atualizar();

        Selection.objects = new Object[] { ratoeira, queijo };
        EditorSceneManager.MarkSceneDirty(ratoeira.scene);
        Debug.Log("Migalha: pus uma ratoeira em " + posRatoeira + " e um queijo envenenado em " + posQueijo +
                  ". Faz Ctrl+S para guardar.");
    }

    // Encontra a altura do chão por baixo de um ponto
    static Vector3 NoChao(Vector3 ponto)
    {
        if (Physics.Raycast(ponto + Vector3.up * 5f, Vector3.down, out RaycastHit hit, 20f))
            return hit.point;
        ponto.y = 0f;
        return ponto;
    }
}
