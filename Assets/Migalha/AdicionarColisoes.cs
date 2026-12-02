using UnityEngine;

// Põe colisões em todos os modelos dentro deste objeto (os modelos da cozinha
// não trazem colisões, e sem elas a Migalha atravessava tudo).
// Põe este script no objeto principal da cozinha.
public class AdicionarColisoes : MonoBehaviour
{
    [Tooltip("Marca tudo como 'Escalavel', para a Migalha poder trepar. " +
             "Deixa desligado na cozinha inteira e liga só em móveis específicos.")]
    public bool tornarEscalavel = false;

    void Awake()
    {
        int adicionadas = 0;

        foreach (MeshFilter mf in GetComponentsInChildren<MeshFilter>(true))
        {
            if (mf.sharedMesh == null) continue;

            if (tornarEscalavel) mf.gameObject.tag = "Escalavel";
            if (mf.GetComponent<Collider>() != null) continue;

            MeshCollider col = mf.gameObject.AddComponent<MeshCollider>();
            col.sharedMesh = mf.sharedMesh;
            adicionadas++;
        }

        Debug.Log("AdicionarColisoes: " + adicionadas + " colisões adicionadas em " + name);
    }
}
