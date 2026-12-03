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
        batches.Dispose(); setPass.Dispose(); draws.Dispose(); tris.Dispose(); verts.Dispose();
    }
}
