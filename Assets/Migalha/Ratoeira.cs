using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Ratoeira: se a Migalha a pisar, fecha-se e a Migalha volta ao início do nível.
// Põe este script num objeto vazio no chão. O desenho da ratoeira é criado sozinho.
[ExecuteAlways]
[RequireComponent(typeof(BoxCollider))]
public class Ratoeira : MonoBehaviour
{
    [Tooltip("Tamanho da ratoeira")]
    public float tamanho = 1f;
    public string mensagem = "Apanhada pela ratoeira!";
    [Tooltip("Segundos até a ratoeira voltar a armar")]
    public float tempoParaRearmar = 3f;
    public AudioClip somDisparo;

    const string NOME = "RatoeiraVisual";

    static readonly Color corMadeira = new Color(0.62f, 0.42f, 0.22f);
    static readonly Color corMetal = new Color(0.7f, 0.7f, 0.72f);
    static readonly Color corIsco = new Color(1f, 0.82f, 0.25f);
    static readonly Dictionary<Color, Material> materiais = new Dictionary<Color, Material>();

    Transform barra;
    bool armada = true;
    AudioSource audioSource;

    void Reset()
    {
        ConfigurarCollider();
    }

    void OnEnable()
    {
        ConfigurarCollider();
        Criar();

        if (Application.isPlaying)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 1f;
        }
    }

    void OnDisable()
    {
        Apagar();
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        UnityEditor.EditorApplication.delayCall += () =>
        {
            if (this != null && isActiveAndEnabled)
            {
                ConfigurarCollider();
                Criar();
            }
        };
    }
#endif

    void ConfigurarCollider()
    {
        BoxCollider col = GetComponent<BoxCollider>();
        col.isTrigger = true;
        col.size = new Vector3(0.55f, 0.25f, 0.32f) * tamanho;
        col.center = new Vector3(0f, 0.12f * tamanho, 0f);
    }

    void OnTriggerEnter(Collider other)
    {
        if (!Application.isPlaying || !armada || !other.CompareTag("Player")) return;
        armada = false;
        StartCoroutine(Disparar(other.transform));
    }

    IEnumerator Disparar(Transform jogador)
    {
        // A Migalha fica presa
        PlayerMovement movimento = jogador.GetComponent<PlayerMovement>();
        if (movimento != null) movimento.enabled = false;

        if (somDisparo != null) audioSource.PlayOneShot(somDisparo);

        // A barra fecha-se com força
        float t = 0f, duracao = 0.08f;
        while (t < duracao)
        {
            t += Time.deltaTime;
            if (barra != null) barra.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(0f, -180f, t / duracao));
            yield return null;
        }
        if (barra != null) barra.localRotation = Quaternion.Euler(0f, 0f, -180f);

        yield return new WaitForSeconds(0.5f);

        // Ecrã preto, a Migalha volta ao início, e o jogo continua
        TransicaoNivel.Ecra(mensagem, () =>
        {
            if (GameManager.instance != null) GameManager.instance.VoltarAoInicio();
            if (movimento != null) movimento.enabled = true;
        });

        yield return new WaitForSeconds(tempoParaRearmar);
        if (barra != null) barra.localRotation = Quaternion.identity;
        armada = true;
    }

    // ---------- Desenho da ratoeira ----------

    void Criar()
    {
        Apagar();

        GameObject visual = new GameObject(NOME);
        if (!Application.isPlaying)
            visual.hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild | HideFlags.HideInHierarchy;
        visual.transform.SetParent(transform, false);
        visual.transform.localScale = Vector3.one * tamanho;

        // Base de madeira
        Peca(visual.transform, PrimitiveType.Cube, new Vector3(0f, 0.015f, 0f), new Vector3(0.5f, 0.03f, 0.26f), corMadeira);

        // Placa do isco com um pedacinho de queijo
        Peca(visual.transform, PrimitiveType.Cube, new Vector3(0.12f, 0.035f, 0f), new Vector3(0.08f, 0.01f, 0.08f), corMetal);
        Peca(visual.transform, PrimitiveType.Cube, new Vector3(0.12f, 0.06f, 0f), new Vector3(0.05f, 0.04f, 0.05f), corIsco);

        // Mola no meio
        GameObject mola = Peca(visual.transform, PrimitiveType.Cylinder, new Vector3(0f, 0.04f, 0f), new Vector3(0.03f, 0.12f, 0.03f), corMetal);
        mola.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

        // Barra em U que roda à volta da mola
        GameObject pivo = new GameObject("Barra");
        pivo.hideFlags = visual.hideFlags;
        pivo.transform.SetParent(visual.transform, false);
        pivo.transform.localPosition = new Vector3(0f, 0.04f, 0f);
        barra = pivo.transform;

        Peca(barra, PrimitiveType.Cube, new Vector3(-0.11f, 0f, 0.11f), new Vector3(0.22f, 0.012f, 0.012f), corMetal);
        Peca(barra, PrimitiveType.Cube, new Vector3(-0.11f, 0f, -0.11f), new Vector3(0.22f, 0.012f, 0.012f), corMetal);
        Peca(barra, PrimitiveType.Cube, new Vector3(-0.22f, 0f, 0f), new Vector3(0.012f, 0.012f, 0.234f), corMetal);

        armada = true;
    }

    GameObject Peca(Transform pai, PrimitiveType tipo, Vector3 posicao, Vector3 escala, Color cor)
    {
        GameObject p = GameObject.CreatePrimitive(tipo);
        Destruir(p.GetComponent<Collider>());
        p.hideFlags = pai.gameObject.hideFlags;
        p.transform.SetParent(pai, false);
        p.transform.localPosition = posicao;
        p.transform.localScale = escala;
        p.GetComponent<Renderer>().sharedMaterial = ObterMaterial(cor);
        return p;
    }

    void Apagar()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform filho = transform.GetChild(i);
            if (filho.name == NOME) Destruir(filho.gameObject);
        }
        barra = null;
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
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.3f);
        materiais[cor] = m;
        return m;
    }
}
