using System.Collections;
using System.IO;
using Unity.Profiling;
using UnityEngine;

// Week 9 measurement helper: averages FPS over a fixed window and reads the same render
// counters the Game view Stats panel shows (via ProfilerRecorder). Appends one row to
// Week9_PerfResults.csv in the project root.
public class PerfSampler : MonoBehaviour
{
    public string label = "Baseline";
    public float warmup = 2f;
    public float window = 5f;
    [Tooltip("Off = classic draw-call setup, so the effect of static batching is visible in the counters.")]
    public bool srpBatcher = false;

    bool prevSrp = true;
    void Awake()
    {
        var urp = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;
        if (urp) { prevSrp = urp.useSRPBatcher; urp.useSRPBatcher = srpBatcher; }
    }
    void OnDestroy()
    {
        var urp = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;
        if (urp) urp.useSRPBatcher = prevSrp;
    }

    ProfilerRecorder gSet, gDraw, gTris, gVerts;
    float gFps; string status = "measuring...";

    void OnEnable()
    {
        gSet = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
        gDraw = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
        gTris = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
        gVerts = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Vertices Count");
    }
    void OnDisable() { gSet.Dispose(); gDraw.Dispose(); gTris.Dispose(); gVerts.Dispose(); }

    void OnGUI()
    {
        gFps = Mathf.Lerp(gFps, 1f / Mathf.Max(Time.unscaledDeltaTime, 1e-4f), 0.05f);
        LabHud.Set($"Condition: {label}\nDraw calls: {gDraw.LastValue}   SetPass: {gSet.LastValue}\nTriangles: {gTris.LastValue / 1000f:F1}k   Vertices: {gVerts.LastValue / 1000f:F1}k\nFPS: {gFps:F0}   ({status})");
        return;
        GUI.Box(new Rect(10, 10, 260, 128), "");
        GUI.Label(new Rect(20, 14, 250, 20), "Condition: " + label);
        GUI.Label(new Rect(20, 34, 250, 20), $"Draw calls: {gDraw.LastValue}    SetPass: {gSet.LastValue}");
        GUI.Label(new Rect(20, 54, 250, 20), $"Triangles: {gTris.LastValue / 1000f:F1}k   Verts: {gVerts.LastValue / 1000f:F1}k");
        GUI.Label(new Rect(20, 74, 250, 20), $"FPS: {gFps:F0}   SRP Batcher: {(srpBatcher ? "on" : "off")}");
        GUI.Label(new Rect(20, 94, 250, 40), status);
    }

    IEnumerator Start()
    {
        var batches = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Batches Count");
        var setPass = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
        var draws = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
        var tris = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
        var verts = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Vertices Count");
        yield return new WaitForSeconds(warmup);
        int frames = 0; float t = 0f;
        while (t < window) { yield return null; frames++; t += Time.unscaledDeltaTime; }
        float fps = frames / t;
        string path = "Week9_PerfResults.csv";
        if (!File.Exists(path)) File.WriteAllText(path, "Condition,Batches,SetPassCalls,DrawCalls,Triangles,Vertices,FPS\n");
        string row = $"{label},{batches.LastValue},{setPass.LastValue},{draws.LastValue},{tris.LastValue},{verts.LastValue},{fps:F1}";
        File.AppendAllText(path, row + "\n");
        Debug.Log("PERF " + row);
        status = $"5 s average saved: {fps:F1} FPS";
        batches.Dispose(); setPass.Dispose(); draws.Dispose(); tris.Dispose(); verts.Dispose();
    }
}
