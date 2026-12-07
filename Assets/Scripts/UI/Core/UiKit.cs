using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

/// <summary>
/// The widget prefabs every screen is built from (panel, button, label, icon, input, list). Screens fill their
/// content in code from these, so the look of every widget lives in one prefab.
/// </summary>
[CreateAssetMenu(menuName = "Snow-Den/UI Kit", fileName = "UiKit")]
public class UiKit : ScriptableObject
{
    public Image panel;
    public Image panelDark;
    public UiButton button;
    public Text label;
    public Image icon;
    public InputField input;
    public ScrollRect list;
    public Font font;
    [Tooltip("The biggest, boldest font: the game title.")]
    public Font titleFont;
    [Tooltip("Large clean capitals for menu buttons and headings.")]
    public Font headingFont;
    [Tooltip("Every label size given in code is multiplied by this, so all text can be made bigger in one place.")]
    [Range(0.5f, 3f)] public float textScale = 1.35f;
    public Color textColour = Color.white;
    public Color mutedColour = new Color(0.75f, 0.8f, 0.86f);
    public Color cashColour = new Color(1f, 0.75f, 0.35f);
    public Color dataColour = new Color(0.4f, 0.9f, 0.9f);
    public Color warnColour = new Color(1f, 0.45f, 0.4f);

    public RectTransform Column(Transform parent, float spacing = 8, TextAnchor align = TextAnchor.UpperCenter, int padding = 0)
    {
        var go = new GameObject("Column", typeof(RectTransform), typeof(VerticalLayoutGroup));
        go.transform.SetParent(parent, false);
        var v = go.GetComponent<VerticalLayoutGroup>();
        v.spacing = spacing;
        v.childAlignment = align;
        v.childControlWidth = true;
        v.childControlHeight = true;
        v.childForceExpandWidth = false;
        v.childForceExpandHeight = false;
        v.padding = new RectOffset(padding, padding, padding, padding);
        return (RectTransform)go.transform;
    }

    public RectTransform Row(Transform parent, float spacing = 8, TextAnchor align = TextAnchor.MiddleLeft)
    {
        var go = new GameObject("Row", typeof(RectTransform), typeof(HorizontalLayoutGroup));
        go.transform.SetParent(parent, false);
        var h = go.GetComponent<HorizontalLayoutGroup>();
        h.spacing = spacing;
        h.childAlignment = align;
        h.childControlWidth = true;
        h.childControlHeight = true;
        h.childForceExpandWidth = false;
        h.childForceExpandHeight = false;
        return (RectTransform)go.transform;
    }

    public Image Panel(Transform parent, bool dark = false)
    {
        return Instantiate(dark ? panelDark : panel, parent, false);
    }

    public Text Label(Transform parent, string text, int size = 20, Color? colour = null, TextAnchor align = TextAnchor.MiddleLeft, float width = -1)
    {
        var t = Instantiate(label, parent, false);
        t.text = text;
        t.fontSize = Mathf.RoundToInt(size * textScale);
        t.color = colour ?? textColour;
        t.alignment = align;
        if (width > 0) Size(t.gameObject, width, -1);
        return t;
    }

    public UiButton Button(Transform parent, string text, UnityAction onClick, float width = 260, float height = 56)
    {
        var b = Instantiate(button, parent, false);
        b.Label.text = text;
        if (onClick == null) onClick = () => { };
        b.Button.onClick.AddListener(onClick);
        b.Button.onClick.AddListener(() => AudioManager.Current?.Play(AudioManager.Current.Library.click, 0.5f));
        Size(b.gameObject, width, height);
        return b;
    }

    /// <summary>A big main-menu button in the heading font.</summary>
    public UiButton BigButton(Transform parent, string text, UnityAction onClick, float width = 680, float height = 84)
    {
        var b = Button(parent, text, onClick, width, height);
        if (headingFont != null) b.Label.font = headingFont;
        b.Label.resizeTextForBestFit = true;
        b.Label.resizeTextMinSize = 16;
        b.Label.resizeTextMaxSize = Mathf.RoundToInt(height * 0.4f);
        return b;
    }

    /// <summary>A title in the title font; the size is not scaled.</summary>
    public Text Title(Transform parent, string text, int size, Color? colour = null)
    {
        var t = Label(parent, text, 1, colour, TextAnchor.MiddleCenter);
        if (titleFont != null) t.font = titleFont;
        t.fontSize = size;
        return t;
    }

    public Image Icon(Transform parent, Sprite sprite, float size = 32)
    {
        var i = Instantiate(icon, parent, false);
        i.sprite = sprite;
        i.enabled = sprite != null;
        Size(i.gameObject, size, size);
        return i;
    }

    public InputField Input(Transform parent, string value, float width = 300)
    {
        var f = Instantiate(input, parent, false);
        f.text = value;
        Size(f.gameObject, width, 60);
        return f;
    }

    /// <summary>A scrolling list; returns the content to fill.</summary>
    public RectTransform List(Transform parent, float width, float height)
    {
        var s = Instantiate(list, parent, false);
        Size(s.gameObject, width, height);
        return s.content;
    }

    public static void Size(GameObject go, float width, float height)
    {
        var le = go.GetComponent<LayoutElement>() ?? go.AddComponent<LayoutElement>();
        if (width >= 0) { le.preferredWidth = width; le.minWidth = width; }
        if (height >= 0) { le.preferredHeight = height; le.minHeight = height; }
    }

    public static void Clear(Transform t)
    {
        for (int i = t.childCount - 1; i >= 0; i--) Destroy(t.GetChild(i).gameObject);
    }

    public static RectTransform Fill(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        return rt;
    }

    public static string Money(int cash) => cash.ToString("N0");
}
