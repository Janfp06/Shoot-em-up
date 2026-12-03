using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Menú principal construido por código. Pon este script en un Empty de una escena vacía
// (solo hace falta la cámara). No necesita Canvas ni botones creados a mano.
public class MainMenu : MonoBehaviour
{
    [Header("Escena")]
    [SerializeField] string gameScene = "Game";

    [Header("Textos")]
    [SerializeField] string title = "TÍTULO DEL JUEGO";
    [SerializeField] string playLabel = "JUGAR";
    [SerializeField] string quitLabel = "SALIR";
    [SerializeField] string hint = "Espacio / Enter: jugar     Esc: salir";

    [Header("Logo (opcional, sustituye al texto del título)")]
    [SerializeField] Sprite logo;
    [SerializeField] float logoWidth = 1100f;
    [SerializeField] float logoY = 200f;

    [Header("Botones")]
    [Tooltip("Altura del botón JUGAR. Más negativo = más abajo.")]
    [SerializeField] float buttonsY = -250f;
    [SerializeField] float buttonSpacing = 120f;

    [Header("Aspecto")]
    [SerializeField] Sprite background;
    [SerializeField] Color backgroundColor = new Color(0.03f, 0.04f, 0.07f, 1f);
    [SerializeField] Color titleColor = new Color(0.85f, 1f, 0.55f, 1f);
    [SerializeField] Color buttonColor = new Color(0.08f, 0.1f, 0.14f, 0.85f);
    [SerializeField] Color buttonHighlight = new Color(0.25f, 0.35f, 0.2f, 1f);
    [SerializeField] int titleSize = 110;
    [SerializeField] float pulseAmount = 0.03f;

    [Header("Música (opcional)")]
    [SerializeField] AudioClip music;
    [SerializeField, Range(0f, 1f)] float musicVolume = 0.4f;

    Font font;
    RectTransform titleRect;
    bool loading;

    void Start()
    {
        Time.timeScale = 1f;
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        BuildUI();

        if (music != null)
        {
            var src = gameObject.AddComponent<AudioSource>();
            src.clip = music;
            src.loop = true;
            src.volume = musicVolume;
            src.Play();
        }
    }

    void Update()
    {
        if (titleRect != null)
            titleRect.localScale = Vector3.one * (1f + Mathf.Sin(Time.time * 1.5f) * pulseAmount);

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)) Play();
        if (Input.GetKeyDown(KeyCode.Escape)) Quit();
    }

    void Play()
    {
        if (loading) return;
        loading = true;
        SceneManager.LoadScene(gameScene);
    }

    void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // ---------- UI ----------

    void BuildUI()
    {
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<StandaloneInputModule>();
        }

        var canvasGo = new GameObject("MenuCanvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();

        // Fondo
        var bg = NewUI("Background", canvasGo.transform);
        Stretch(bg);
        var bgImg = bg.gameObject.AddComponent<Image>();
        bgImg.sprite = background;
        bgImg.color = background != null ? Color.white : backgroundColor;
        bgImg.preserveAspect = false;

        // Título
        titleRect = NewUI("Title", canvasGo.transform);
        titleRect.anchorMin = titleRect.anchorMax = new Vector2(0.5f, 0.5f);
        if (logo != null)
        {
            float aspect = logo.rect.height / logo.rect.width;
            titleRect.sizeDelta = new Vector2(logoWidth, logoWidth * aspect);
            titleRect.anchoredPosition = new Vector2(0f, logoY);
            var li = titleRect.gameObject.AddComponent<Image>();
            li.sprite = logo;
            li.preserveAspect = true;
            li.raycastTarget = false;
        }
        else
        {
            titleRect.sizeDelta = new Vector2(1600f, 220f);
            titleRect.anchoredPosition = new Vector2(0f, 220f);
            var t = titleRect.gameObject.AddComponent<Text>();
            SetupText(t, title, titleSize, titleColor);
            var shadow = titleRect.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.8f);
            shadow.effectDistance = new Vector2(4f, -4f);
        }

        // Botones
        CreateButton(playLabel, new Vector2(0f, buttonsY), Play, canvasGo.transform);
        CreateButton(quitLabel, new Vector2(0f, buttonsY - buttonSpacing), Quit, canvasGo.transform);

        // Ayuda
        var h = NewUI("Hint", canvasGo.transform);
        h.anchorMin = new Vector2(0f, 0f);
        h.anchorMax = new Vector2(1f, 0f);
        h.pivot = new Vector2(0.5f, 0f);
        h.sizeDelta = new Vector2(0f, 80f);
        h.anchoredPosition = new Vector2(0f, 20f);
        var ht = h.gameObject.AddComponent<Text>();
        SetupText(ht, hint, 32, new Color(1f, 1f, 1f, 0.55f));
    }

    void CreateButton(string label, Vector2 pos, UnityAction action, Transform parent)
    {
        var rt = NewUI(label + "Button", parent);
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(460f, 100f);
        rt.anchoredPosition = pos;

        var img = rt.gameObject.AddComponent<Image>();
        img.color = Color.white;

        var btn = rt.gameObject.AddComponent<Button>();
        btn.targetGraphic = img;
        var colors = btn.colors;
        colors.normalColor = buttonColor;
        colors.highlightedColor = buttonHighlight;
        colors.pressedColor = buttonHighlight * 0.8f;
        colors.selectedColor = buttonColor;
        btn.colors = colors;
        btn.onClick.AddListener(action);

        var txtRt = NewUI("Label", rt);
        Stretch(txtRt);
        var txt = txtRt.gameObject.AddComponent<Text>();
        SetupText(txt, label, 48, Color.white);
        txt.raycastTarget = false;
    }

    void SetupText(Text t, string content, int size, Color color)
    {
        t.font = font;
        t.text = content;
        t.fontSize = size;
        t.color = color;
        t.alignment = TextAnchor.MiddleCenter;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
    }

    static RectTransform NewUI(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }
}
