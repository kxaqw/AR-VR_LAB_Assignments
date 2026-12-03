using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;
 
public class UIHitTargetAuditor : EditorWindow
{
    // Meta's touch best-practices guidance: interactive
    // elements at least 22mm x 22mm, 12mm apart.
    private const float MinSizeMM = 22f;
    private Vector2 scroll;
    private List<string> results = new List<string>();
 
    [MenuItem("XR Lab/UI Hit-Target Auditor")]
    public static void ShowWindow()
    {
        GetWindow<UIHitTargetAuditor>("Hit-Target Auditor");
    }
 
    private void OnGUI()
    {
        EditorGUILayout.HelpBox(
            "Scans Selectable UI graphics in the open scene " +
            "and estimates real-world size from the canvas's " +
            "lossy scale. Desk-check any FAIL in Scene view — " +
            "this is an estimate, not a guarantee.",
            MessageType.Info);
 
        if (GUILayout.Button("Scan Open Scene"))
            Scan();
 
        scroll = EditorGUILayout.BeginScrollView(scroll);
        foreach (var line in results)
            EditorGUILayout.LabelField(line,
                EditorStyles.wordWrappedLabel);
        EditorGUILayout.EndScrollView();
    }
 
    private void Scan()
    {
        results.Clear();
        var graphics = FindObjectsByType<Graphic>(FindObjectsInactive.Include, FindObjectsSortMode.None)  // FindObjectsOfType is obsolete in Unity 6.6
            .Where(g => g.GetComponent<Selectable>() != null)
            .ToList();
 
        if (graphics.Count == 0)
        {
            results.Add("No Selectable UI graphics found.");
            return;
        }
 
        foreach (var g in graphics)
        {
            var rt = g.rectTransform;
            var canvas = g.GetComponentInParent<Canvas>();
            float scale = canvas != null
                ? canvas.transform.lossyScale.x : 1f;
            float wMM = rt.rect.width * scale * 1000f;
            float hMM = rt.rect.height * scale * 1000f;
            bool pass = wMM >= MinSizeMM && hMM >= MinSizeMM;
            string tag = pass ? "PASS" : "FAIL";
            results.Add(
                $"[{tag}] {g.name}: ~{wMM:F0}x{hMM:F0}mm");
        }
    }

    // Automation hook: same Scan(), results returned for logging.
    public static List<string> RunScan()
    {
        var w = CreateInstance<UIHitTargetAuditor>();
        w.Scan();
        var r = new List<string>(w.results);
        DestroyImmediate(w);
        return r;
    }
}
