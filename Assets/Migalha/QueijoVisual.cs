using System.Collections.Generic;
using UnityEngine;

// Transforma o cubo amarelo numa fatia de queijo (com casca e buracos).
// Põe este script em cada Queijo. O cubo fica invisível, mas continua a ser
// ele que deteta a Migalha, por isso o script Queijo continua a funcionar igual.
[ExecuteAlways]
public class QueijoVisual : MonoBehaviour
{
    [Tooltip("Tamanho da fatia (1 = do tamanho do cubo)")]
    public float tamanho = 1.3f;

    [Tooltip("Queijo envenenado: fica ligeiramente esverdeado")]
    public bool envenenado = false;

    static readonly Color corQueijo = new Color(1f, 0.82f, 0.25f);
    static readonly Color corCasca = new Color(0.93f, 0.58f, 0.12f);
    static readonly Color corBuracos = new Color(0.8f, 0.58f, 0.1f);

    static readonly Color corQueijoVeneno = new Color(0.8f, 0.85f, 0.3f);
    static readonly Color corCascaVeneno = new Color(0.55f, 0.62f, 0.18f);
    static readonly Color corBuracosVeneno = new Color(0.45f, 0.6f, 0.2f);

    Color CorQueijo => envenenado ? corQueijoVeneno : corQueijo;
    Color CorCasca => envenenado ? corCascaVeneno : corCasca;
    Color CorBuracos => envenenado ? corBuracosVeneno : corBuracos;

    const string NOME = "QueijoVisual";

    // Medidas da fatia (antes de aplicar o tamanho)
    const float ALTURA = 0.225f;  // metade da altura
    const float LARGURA = 0.35f;  // metade da largura da casca
    const float COMPRIMENTO = 0.45f;

    static Mesh malhaFatia;
    static readonly Dictionary<Color, Material> materiais = new Dictionary<Color, Material>();

    void OnEnable()
    {
        MeshRenderer cubo = GetComponent<MeshRenderer>();
        if (cubo != null) cubo.enabled = false;
        Criar();
    }

    void OnDisable()
    {
        Apagar();
    }

#if UNITY_EDITOR
    // Atualiza o queijo quando mudas o tamanho ou o "envenenado" no Inspector
    void OnValidate()
    {
        UnityEditor.EditorApplication.delayCall += () =>
        {
            if (this != null && isActiveAndEnabled) Criar();
        };
    }
#endif

    public void Atualizar()
    {
        if (isActiveAndEnabled) Criar();
    }

    void Criar()
    {
        Apagar();

        GameObject visual = new GameObject(NOME);
        if (!Application.isPlaying)
            visual.hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild | HideFlags.HideInHierarchy;

        visual.transform.SetParent(transform, false);
        // Encosta a base da fatia à base do cubo e centra-a para rodar bem
        visual.transform.localPosition = new Vector3(0f, -0.5f + ALTURA * tamanho, -0.15f * tamanho);
        visual.transform.localScale = Vector3.one * tamanho;

        visual.AddComponent<MeshFilter>().sharedMesh = MalhaFatia();
        visual.AddComponent<MeshRenderer>().sharedMaterials = new[] { ObterMaterial(CorQueijo), ObterMaterial(CorCasca) };

        // Buracos no topo
        CriarBuraco(visual, new Vector3(-0.06f, ALTURA, 0.12f), Vector3.up, 0.14f);
        CriarBuraco(visual, new Vector3(0.14f, ALTURA, 0.3f), Vector3.up, 0.09f);
        CriarBuraco(visual, new Vector3(-0.02f, ALTURA, -0.15f), Vector3.up, 0.07f);

        // Buracos nos lados cortados
        Vector3 normalEsq = new Vector3(-0.9f, 0f, -0.35f).normalized;
        Vector3 normalDir = new Vector3(0.9f, 0f, -0.35f).normalized;
        CriarBuraco(visual, PontoNoLado(-1f, 0.55f, 0.03f), normalEsq, 0.12f);
        CriarBuraco(visual, PontoNoLado(-1f, 0.25f, -0.1f), normalEsq, 0.07f);
        CriarBuraco(visual, PontoNoLado(1f, 0.65f, -0.06f), normalDir, 0.11f);
        CriarBuraco(visual, PontoNoLado(1f, 0.3f, 0.08f), normalDir, 0.08f);
    }

    // lado: -1 = esquerdo, 1 = direito; t: 0 = ponta, 1 = casca
    static Vector3 PontoNoLado(float lado, float t, float y)
    {
        Vector3 ponta = new Vector3(0f, y, -COMPRIMENTO);
        Vector3 canto = new Vector3(lado * LARGURA, y, COMPRIMENTO);
        return Vector3.Lerp(ponta, canto, t);
    }

    void CriarBuraco(GameObject pai, Vector3 posicao, Vector3 normal, float diametro)
    {
        GameObject buraco = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        Destruir(buraco.GetComponent<Collider>());
        buraco.name = "Buraco";
        buraco.hideFlags = pai.hideFlags;
        buraco.transform.SetParent(pai.transform, false);
        buraco.transform.localPosition = posicao - normal * diametro * 0.12f;
        buraco.transform.localRotation = Quaternion.LookRotation(normal);
        buraco.transform.localScale = new Vector3(diametro, diametro, diametro * 0.35f);
        Renderer r = buraco.GetComponent<Renderer>();
        r.sharedMaterial = ObterMaterial(CorBuracos);
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    void Apagar()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform filho = transform.GetChild(i);
            if (filho.name == NOME) Destruir(filho.gameObject);
        }
    }

    static void Destruir(Object o)
    {
        if (o == null) return;
        if (Application.isPlaying) Destroy(o);
        else DestroyImmediate(o);
    }

    static Material ObterMaterial(Color cor)
    {
        if (materiais.TryGetValue(cor, out Material m) && m != null) return m;

        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");

        m = new Material(shader);
        m.hideFlags = HideFlags.DontSave;
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", cor);
        m.color = cor;
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.25f);
        materiais[cor] = m;
        return m;
    }

    // Fatia em forma de triângulo: ponta à frente (-Z), casca atrás (+Z)
    static Mesh MalhaFatia()
    {
        if (malhaFatia != null) return malhaFatia;

        float h = ALTURA, w = LARGURA, c = COMPRIMENTO;
        Vector3 pontaB = new Vector3(0, -h, -c), pontaC = new Vector3(0, h, -c);
        Vector3 esqB = new Vector3(-w, -h, c), esqC = new Vector3(-w, h, c);
        Vector3 dirB = new Vector3(w, -h, c), dirC = new Vector3(w, h, c);

        List<Vector3> vertices = new List<Vector3>();
        List<int> trisQueijo = new List<int>();
        List<int> trisCasca = new List<int>();

        void Tri(List<int> lista, Vector3 a, Vector3 b, Vector3 d, Vector3 normalFora)
        {
            // Garante que a face fica virada para fora
            if (Vector3.Dot(Vector3.Cross(b - a, d - a), normalFora) < 0f)
            {
                Vector3 tmp = b; b = d; d = tmp;
            }
            int i = vertices.Count;
            vertices.Add(a); vertices.Add(b); vertices.Add(d);
            lista.Add(i); lista.Add(i + 1); lista.Add(i + 2);
        }

        void Quad(List<int> lista, Vector3 a, Vector3 b, Vector3 d, Vector3 e, Vector3 normalFora)
        {
            Tri(lista, a, b, d, normalFora);
            Tri(lista, a, d, e, normalFora);
        }

        Vector3 normalEsq = new Vector3(-0.9f, 0f, -0.35f);
        Vector3 normalDir = new Vector3(0.9f, 0f, -0.35f);

        Tri(trisQueijo, pontaC, esqC, dirC, Vector3.up);       // topo
        Tri(trisQueijo, pontaB, dirB, esqB, Vector3.down);     // base
        Quad(trisQueijo, pontaB, pontaC, esqC, esqB, normalEsq); // lado esquerdo
        Quad(trisQueijo, pontaB, dirB, dirC, pontaC, normalDir); // lado direito
        Quad(trisCasca, dirB, dirC, esqC, esqB, Vector3.forward); // casca

        malhaFatia = new Mesh { name = "FatiaQueijo", hideFlags = HideFlags.DontSave };
        malhaFatia.SetVertices(vertices);
        malhaFatia.subMeshCount = 2;
        malhaFatia.SetTriangles(trisQueijo, 0);
        malhaFatia.SetTriangles(trisCasca, 1);
        malhaFatia.RecalculateNormals();
        malhaFatia.RecalculateBounds();
        return malhaFatia;
    }
}
