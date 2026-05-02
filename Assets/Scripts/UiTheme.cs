using TMPro;
using UnityEngine;
using UnityEngine.UI;

public static class UiTheme
{
    public static readonly Color PanelColor = new Color(0.06f, 0.09f, 0.13f, 0.92f);
    public static readonly Color ButtonColor = new Color(0.18f, 0.27f, 0.38f, 0.95f);
    public static readonly Color ButtonHighlightColor = new Color(0.25f, 0.38f, 0.52f, 1f);
    public static readonly Color ButtonPressedColor = new Color(0.12f, 0.19f, 0.28f, 1f);
    public static readonly Color BodyColor = Color.white;
    public static readonly Color AccentColor = new Color(1f, 0.92f, 0.66f, 1f);

    public static void StylePanel(Image image, Color? color = null)
    {
        if (image == null)
        {
            return;
        }

        image.color = color ?? PanelColor;
    }

    public static void StyleTitle(TMP_Text text, float fontSize = 52f, Color? color = null)
    {
        if (text == null)
        {
            return;
        }

        text.alignment = TextAlignmentOptions.Center;
        text.fontSize = fontSize;
        text.color = color ?? Color.white;
        text.fontStyle = FontStyles.Bold;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.overflowMode = TextOverflowModes.Overflow;
        text.margin = Vector4.zero;
        text.enableAutoSizing = false;
    }

    public static void StyleBody(TMP_Text text, float fontSize = 24f, Color? color = null, TextAlignmentOptions alignment = TextAlignmentOptions.Left)
    {
        if (text == null)
        {
            return;
        }

        text.alignment = alignment;
        text.fontSize = fontSize;
        text.color = color ?? BodyColor;
        text.fontStyle = FontStyles.Bold;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.overflowMode = TextOverflowModes.Overflow;
        text.margin = Vector4.zero;
        text.enableAutoSizing = false;
    }

    public static void StyleButton(Button button, string labelText, float fontSize = 26f)
    {
        if (button == null)
        {
            return;
        }

        Image image = button.GetComponent<Image>();
        if (image != null)
        {
            image.color = ButtonColor;
        }

        ColorBlock colors = button.colors;
        colors.normalColor = ButtonColor;
        colors.highlightedColor = ButtonHighlightColor;
        colors.pressedColor = ButtonPressedColor;
        colors.selectedColor = ButtonHighlightColor;
        colors.disabledColor = new Color(0.12f, 0.12f, 0.12f, 0.8f);
        button.colors = colors;

        TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
        if (label != null)
        {
            label.text = labelText;
            StyleBody(label, fontSize, Color.white, TextAlignmentOptions.Center);
            label.raycastTarget = false;
        }
    }
}