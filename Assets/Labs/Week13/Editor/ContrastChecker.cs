using UnityEditor;
using UnityEngine;
 
public class ContrastChecker : EditorWindow
{
    private Color colorA = Color.white;
    private Color colorB = Color.black;
    private bool isLargeText = false;
 
    [MenuItem("XR Lab/Contrast Checker")]
    public static void ShowWindow()
    {
        GetWindow<ContrastChecker>("Contrast Checker");
    }
 
    private void OnGUI()
    {
        colorA = EditorGUILayout.ColorField(
            "Text Color", colorA);
        colorB = EditorGUILayout.ColorField(
            "Background Color", colorB);
        isLargeText = EditorGUILayout.Toggle(
            "Large Text (18pt+/14pt bold)", isLargeText);
 
        float ratio = ContrastRatio(colorA, colorB);
        float threshold = isLargeText ? 3.0f : 4.5f;
        bool passes = ratio >= threshold;
 
        EditorGUILayout.Space();
        EditorGUILayout.LabelField(
            $"Contrast ratio: {ratio:F2} : 1");
        EditorGUILayout.LabelField(
            $"WCAG AA threshold: {threshold:F1} : 1");
 
        var old = GUI.color;
        GUI.color = passes ? Color.green : Color.red;
        GUILayout.Label(passes ? "PASS" : "FAIL",
            EditorStyles.boldLabel);
        GUI.color = old;
    }
 
    private float ContrastRatio(Color a, Color b)
    {
        float la = RelativeLuminance(a);
        float lb = RelativeLuminance(b);
        float lighter = Mathf.Max(la, lb);
        float darker = Mathf.Min(la, lb);
        return (lighter + 0.05f) / (darker + 0.05f);
    }
 
    private float RelativeLuminance(Color c)
    {
        float r = Channel(c.r);
        float g = Channel(c.g);
        float b = Channel(c.b);
        return 0.2126f * r + 0.7152f * g + 0.0722f * b;
    }
 
    private float Channel(float v)
    {
        return v <= 0.03928f
            ? v / 12.92f
            : Mathf.Pow((v + 0.055f) / 1.055f, 2.4f);
    }
}
