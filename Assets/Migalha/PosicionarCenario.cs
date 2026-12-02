using UnityEngine;

// Mede o cenário (ex.: a cozinha) e põe-no assente no chão, centrado num ponto.
// Como usar: põe este script no objeto da cozinha, escolhe a escala e o centro,
// e depois carrega nos 3 pontinhos (⋮) do componente -> "Colocar no chão".
public class PosicionarCenario : MonoBehaviour
{
    [Tooltip("Tamanho do cenário (1 = tamanho original)")]
    public float escala = 1f;

    [Tooltip("Onde fica o centro do cenário (X e Z) e a altura do chão (Y)")]
    public Vector3 centro = Vector3.zero;

    [Header("Limpeza")]
    [Tooltip("Peças com altura (Y local) acima deste valor são apagadas")]
    public float alturaMaxima = 15f;
    [Tooltip("Peças a mais de esta distância (X) do meio da cozinha são apagadas")]
    public float distanciaMaxima = 40f;

    [ContextMenu("Apagar peças a mais")]
    public void ApagarPecasAMais()
    {
        // Calcula o meio (em X) de todas as peças
        float somaX = 0f;
        int n = transform.childCount;
        if (n == 0) return;
        for (int i = 0; i < n; i++) somaX += transform.GetChild(i).localPosition.x;
        float meioX = somaX / n;

        int apagadas = 0;
        for (int i = n - 1; i >= 0; i--)
        {
            Transform peca = transform.GetChild(i);
            bool alta = peca.localPosition.y > alturaMaxima;
            bool longe = Mathf.Abs(peca.localPosition.x - meioX) > distanciaMaxima;
            if (!alta && !longe) continue;

#if UNITY_EDITOR
            UnityEditor.Undo.DestroyObjectImmediate(peca.gameObject);
#else
            DestroyImmediate(peca.gameObject);
#endif
            apagadas++;
        }

        Debug.Log("PosicionarCenario: apaguei " + apagadas + " peças. Ficaram " + transform.childCount + ".");
    }

    [ContextMenu("Colocar no chão")]
    public void ColocarNoChao()
    {
#if UNITY_EDITOR
        UnityEditor.Undo.RecordObject(transform, "Colocar cenário no chão");
#endif
        transform.localScale = Vector3.one * escala;

        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
        {
            Debug.LogWarning("PosicionarCenario: não encontrei nenhum objeto visível.");
            return;
        }

        Bounds limites = renderers[0].bounds;
        foreach (Renderer r in renderers) limites.Encapsulate(r.bounds);

        // Move tudo para o centro escolhido, com a base no chão
        Vector3 deslocamento = new Vector3(
            centro.x - limites.center.x,
            centro.y - limites.min.y,
            centro.z - limites.center.z);
        transform.position += deslocamento;

        Debug.Log("PosicionarCenario: o cenário mede " +
                  limites.size.x.ToString("0.0") + " de largura, " +
                  limites.size.y.ToString("0.0") + " de altura e " +
                  limites.size.z.ToString("0.0") + " de comprimento.");

#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(transform);
#endif
    }
}
