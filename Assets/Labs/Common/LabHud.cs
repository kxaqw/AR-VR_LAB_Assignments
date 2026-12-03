using UnityEngine;
using UnityEngine.UI;

// Small screen-space text panel (uGUI) for desktop captures of the labs.
public static class LabHud
{
    static Text text;

    public static void Set(string s)
    {
        if (text == null)
        {
            var go = new GameObject("LabHud");
            var c = go.AddComponent<Canvas>(); c.renderMode = RenderMode.ScreenSpaceCamera; c.worldCamera = Camera.main; c.planeDistance = 0.4f; c.sortingOrder = 999;
            var sc = go.AddComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new Vector2(1600, 900);
            var bg = new GameObject("Bg").AddComponent<Image>(); bg.transform.SetParent(go.transform, false);
            bg.color = new Color(0.05f, 0.08f, 0.12f, 0.82f);
            var rt = bg.rectTransform; rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0, 1); rt.anchoredPosition = new Vector2(16, -16); rt.sizeDelta = new Vector2(560, 150);
            text = new GameObject("Text").AddComponent<Text>(); text.transform.SetParent(bg.transform, false);
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); text.fontSize = 24; text.color = Color.white;
            var tr = text.rectTransform; tr.anchorMin = Vector2.zero; tr.anchorMax = Vector2.one; tr.offsetMin = new Vector2(16, 10); tr.offsetMax = new Vector2(-12, -10);
            var fit = bg.gameObject.AddComponent<ContentSizeFitter>(); fit.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var vl = bg.gameObject.AddComponent<VerticalLayoutGroup>(); vl.padding = new RectOffset(16, 12, 10, 10); vl.childControlHeight = true; vl.childControlWidth = true;
        }
        text.text = s;
    }
}
