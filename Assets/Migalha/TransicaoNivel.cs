using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

// Ecrã preto com texto entre níveis.
// Não precisas de pôr este script em nenhum objeto: ele cria-se sozinho
// quando alguém chama TransicaoNivel.IrPara(...).
public class TransicaoNivel : MonoBehaviour
{
    static TransicaoNivel instancia;

    CanvasGroup grupo;
    TextMeshProUGUI texto;
    bool aDecorrer;

    public static void IrPara(string nomeCena, string titulo, float duracaoFade = 1f)
    {
        if (instancia == null) Criar();
        if (instancia.aDecorrer) return;
        instancia.StartCoroutine(instancia.Transicao(nomeCena, titulo, duracaoFade));
    }

    // Escurece o ecrã com uma mensagem, corre "aMeio" quando está tudo preto
    // (ex.: mudar a Migalha de sítio) e volta a clarear.
    public static void Ecra(string titulo, System.Action aMeio, float duracaoFade = 0.4f, float espera = 1.2f)
    {
        if (instancia == null) Criar();
        if (instancia.aDecorrer)
        {
            // Já há outra transição a decorrer: faz só a ação
            aMeio?.Invoke();
            return;
        }
        instancia.StartCoroutine(instancia.EcraRotina(titulo, aMeio, duracaoFade, espera));
    }

    IEnumerator EcraRotina(string titulo, System.Action aMeio, float duracaoFade, float espera)
    {
        aDecorrer = true;
        grupo.blocksRaycasts = true;
        texto.text = titulo;

        yield return Fade(0f, 1f, duracaoFade);
        aMeio?.Invoke();
        yield return new WaitForSecondsRealtime(espera);
        yield return Fade(1f, 0f, duracaoFade);

        texto.text = "";
        grupo.blocksRaycasts = false;
        aDecorrer = false;
    }

    static void Criar()
    {
        GameObject go = new GameObject("TransicaoNivel");
        DontDestroyOnLoad(go); // sobrevive à troca de cena para fazer o fade de entrada
        instancia = go.AddComponent<TransicaoNivel>();

        Canvas canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999; // fica por cima de tudo

        CanvasScaler scaler = go.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        instancia.grupo = go.AddComponent<CanvasGroup>();
        instancia.grupo.alpha = 0f;
        instancia.grupo.blocksRaycasts = false;

        // Fundo preto a ocupar o ecrã todo
        GameObject fundo = new GameObject("Fundo", typeof(RectTransform), typeof(Image));
        fundo.transform.SetParent(go.transform, false);
        EsticarNoEcra(fundo.GetComponent<RectTransform>());
        fundo.GetComponent<Image>().color = Color.black;

        // Texto ao centro
        GameObject titulo = new GameObject("Titulo", typeof(RectTransform));
        titulo.transform.SetParent(go.transform, false);
        EsticarNoEcra(titulo.GetComponent<RectTransform>());
        instancia.texto = titulo.AddComponent<TextMeshProUGUI>();
        instancia.texto.alignment = TextAlignmentOptions.Center;
        instancia.texto.fontSize = 80;
        instancia.texto.color = Color.white;
        instancia.texto.text = "";
    }

    static void EsticarNoEcra(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    IEnumerator Transicao(string nomeCena, string titulo, float duracaoFade)
    {
        aDecorrer = true;
        grupo.blocksRaycasts = true;
        texto.text = titulo;

        // 1. Escurecer o ecrã
        yield return Fade(0f, 1f, duracaoFade);
        yield return new WaitForSecondsRealtime(1.5f);

        if (string.IsNullOrEmpty(nomeCena))
        {
            // Ainda não há próximo nível: fica no ecrã preto com a mensagem
            aDecorrer = false;
            yield break;
        }

        if (!Application.CanStreamedLevelBeLoaded(nomeCena))
        {
            Debug.LogError("A cena '" + nomeCena + "' não existe ou não está na Scene List (File > Build Profiles).");
            texto.text = "Erro: cena '" + nomeCena + "' não encontrada";
            aDecorrer = false;
            yield break;
        }

        // 2. Carregar o próximo nível
        AsyncOperation carregamento = SceneManager.LoadSceneAsync(nomeCena);
        while (!carregamento.isDone) yield return null;
        yield return new WaitForSecondsRealtime(0.3f);

        // 3. Clarear o ecrã no novo nível
        yield return Fade(1f, 0f, duracaoFade);
        texto.text = "";
        grupo.blocksRaycasts = false;
        aDecorrer = false;
    }

    IEnumerator Fade(float de, float para, float duracao)
    {
        float t = 0f;
        while (t < duracao)
        {
            t += Time.unscaledDeltaTime;
            grupo.alpha = Mathf.Lerp(de, para, t / duracao);
            yield return null;
        }
        grupo.alpha = para;
    }
}
