using System.Collections;
using UnityEngine;
using TMPro;

// Põe este script num objeto vazio à entrada do cano.
// A seta azul (eixo Z) do objeto deve apontar PARA DENTRO do cano.
[RequireComponent(typeof(BoxCollider))]
public class SaidaCano : MonoBehaviour
{
    [Header("Próximo nível")]
    [Tooltip("Nome exato da cena do próximo nível. Vazio = mostra 'Nível concluído!'")]
    public string nomeProximaCena = "";
    public string tituloTransicao = "Nível 2";

    [Header("Grelha que tapa o cano")]
    public GameObject grelha;
    public float forcaQueda = 2f;

    [Header("Luz do cano (criada automaticamente se ficar vazio)")]
    public Light luzCano;
    public Color corLuz = new Color(1f, 0.8f, 0.3f);
    public float intensidadeLuz = 4f;

    [Header("Buraco escuro na boca do cano")]
    public bool criarBuracoEscuro = true;
    public float diametroBuraco = 0.5f;
    [Tooltip("Distância da EntradaCano até à ponta do cano (negativo = para fora)")]
    public float posicaoBuraco = -0.11f;

    [Header("Animação de entrar no cano")]
    public float distanciaParaDentro = 0.8f;
    public float duracaoEntrada = 0.8f;

    [Header("Sons (opcional)")]
    public AudioClip somAbrir;
    public AudioClip somEntrar;

    [Header("Mensagem no Ecrã")]
    public TextMeshProUGUI textoAviso;

    bool aberto = false;
    bool usado = false;
    AudioSource audioSource;

    // Corre quando adicionas o script no Inspector: prepara o trigger
    void Reset()
    {
        BoxCollider col = GetComponent<BoxCollider>();
        col.isTrigger = true;
        col.size = new Vector3(1f, 1f, 0.5f);
    }

    void Start()
    {
        GetComponent<BoxCollider>().isTrigger = true;

        // Se o campo Texto Aviso ficou vazio, procura o objeto "TextoAviso" na cena
        if (textoAviso == null)
        {
            GameObject aviso = GameObject.Find("TextoAviso");
            if (aviso != null) textoAviso = aviso.GetComponent<TextMeshProUGUI>();
        }

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 1f;

        if (luzCano == null)
        {
            GameObject luzGO = new GameObject("LuzCano");
            luzGO.transform.SetParent(transform, false);
            luzGO.transform.localPosition = new Vector3(0f, 0f, 0.3f);
            luzCano = luzGO.AddComponent<Light>();
            luzCano.type = LightType.Point;
            luzCano.range = 3f;
            luzCano.color = corLuz;
        }
        luzCano.enabled = false;

        if (criarBuracoEscuro) CriarBuracoEscuro();

        if (GameManager.instance != null)
        {
            GameManager.instance.AoApanharTodos += Abrir;
            if (GameManager.instance.TemTodosQueijos) Abrir();
        }
    }

    void OnDestroy()
    {
        if (GameManager.instance != null)
            GameManager.instance.AoApanharTodos -= Abrir;
    }

    void Abrir()
    {
        if (aberto) return;
        aberto = true;

        // A grelha solta-se e cai para fora do cano
        if (grelha != null)
        {
            Rigidbody rb = grelha.GetComponent<Rigidbody>();
            if (rb == null) rb = grelha.AddComponent<Rigidbody>();
            rb.isKinematic = false;
            rb.AddForce((-transform.forward + Vector3.up * 0.5f) * forcaQueda, ForceMode.Impulse);
            rb.AddTorque(Random.insideUnitSphere * forcaQueda, ForceMode.Impulse);
        }

        StartCoroutine(PiscarLuz());

        if (somAbrir != null) audioSource.PlayOneShot(somAbrir);

        MostrarMensagem("O cano abriu! Foge por lá!");
    }

    IEnumerator PiscarLuz()
    {
        luzCano.enabled = true;
        while (true)
        {
            // Pulsa devagar para chamar a atenção
            luzCano.intensity = intensidadeLuz * (0.7f + 0.3f * Mathf.Sin(Time.time * 4f));
            yield return null;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player") || usado) return;

        if (!aberto)
        {
            int faltam = GameManager.instance != null ? GameManager.instance.QueijosEmFalta : 0;
            MostrarMensagem("O cano está tapado! Ainda faltam " + faltam + " queijos.");
            return;
        }

        usado = true;

        // Tira o controlo ao jogador durante a transição
        PlayerMovement movimento = other.GetComponent<PlayerMovement>();
        if (movimento != null) movimento.enabled = false;

        if (somEntrar != null) audioSource.PlayOneShot(somEntrar);

        // A Migalha entra sozinha no cano enquanto o ecrã escurece
        StartCoroutine(EntrarNoCano(other.transform));

        string titulo = string.IsNullOrEmpty(nomeProximaCena) ? "Nível concluído!" : tituloTransicao;
        TransicaoNivel.IrPara(nomeProximaCena, titulo);
    }

    IEnumerator EntrarNoCano(Transform jogador)
    {
        // Desliga a colisão do jogador para ele poder "atravessar" o cilindro
        CharacterController cc = jogador.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        Vector3 inicio = jogador.position;
        Vector3 alvo = transform.position + transform.forward * distanciaParaDentro;
        Quaternion rotInicio = jogador.rotation;
        Quaternion rotAlvo = Quaternion.LookRotation(transform.forward);

        float t = 0f;
        while (t < duracaoEntrada)
        {
            t += Time.deltaTime;
            float p = t / duracaoEntrada;
            jogador.position = Vector3.Lerp(inicio, alvo, p);
            jogador.rotation = Quaternion.Slerp(rotInicio, rotAlvo, p * 3f);
            yield return null;
        }
    }

    void CriarBuracoEscuro()
    {
        // Um disco preto encostado à ponta do cano, para parecer que é oco
        GameObject buraco = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        buraco.name = "BuracoEscuro";
        Destroy(buraco.GetComponent<Collider>());
        buraco.transform.SetParent(transform, false);
        buraco.transform.localPosition = new Vector3(0f, 0f, posicaoBuraco);
        buraco.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        buraco.transform.localScale = new Vector3(diametroBuraco, 0.005f, diametroBuraco);

        Renderer r = buraco.GetComponent<Renderer>();
        r.material.color = Color.black;
        if (r.material.HasProperty("_Smoothness")) r.material.SetFloat("_Smoothness", 0f);
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    void MostrarMensagem(string mensagem)
    {
        if (textoAviso == null) return;
        StopCoroutine(nameof(LimparMensagem));
        textoAviso.text = mensagem;
        StartCoroutine(nameof(LimparMensagem));
    }

    IEnumerator LimparMensagem()
    {
        yield return new WaitForSeconds(3f);
        textoAviso.text = "";
    }
}
