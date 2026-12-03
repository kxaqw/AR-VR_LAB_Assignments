using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEditor.SceneManagement;
using UnityEngine;

// Editor automation bridge: reads XRLabBridge/command.txt, runs each line, logs to XRLabBridge/log.txt.
// Commands: refresh | menu <path> | call <Type.Method> | open <scene path> | play | stop | save
[InitializeOnLoad]
public static class XRLabBridge
{
    const string Dir = "XRLabBridge";
    static readonly string CmdFile = Path.Combine(Dir, "command.txt");
    static readonly string LogFile = Path.Combine(Dir, "log.txt");
    static double next;

    static XRLabBridge()
    {
        Directory.CreateDirectory(Dir);
        EditorApplication.update += Tick;
        Application.logMessageReceivedThreaded += (msg, stack, type) =>
        {
            if (type == LogType.Log && msg.StartsWith("[Bridge]")) return;
            string line = $"{DateTime.Now:HH:mm:ss} [{type}] {msg}";
            if (type == LogType.Exception || type == LogType.Error) line += "\n    " + (stack ?? "").Split('\n').FirstOrDefault();
            Append(line);
        };
        CompilationPipeline.assemblyCompilationFinished += (asm, msgs) =>
        {
            foreach (var m in msgs.Where(m => m.type == CompilerMessageType.Error))
                Append($"{DateTime.Now:HH:mm:ss} [CompileError] {m.message}");
        };
        Append($"{DateTime.Now:HH:mm:ss} [Bridge] domain loaded; playing={EditorApplication.isPlaying}");
    }

    static void Append(string s)
    {
        try { File.AppendAllText(LogFile, s + "\n"); } catch { }
    }

    static void Tick()
    {
        if (EditorApplication.timeSinceStartup < next) return;
        next = EditorApplication.timeSinceStartup + 0.5;
        if (!File.Exists(CmdFile)) return;
        string[] lines;
        try { lines = File.ReadAllLines(CmdFile); File.Delete(CmdFile); }
        catch { return; }
        foreach (var raw in lines)
        {
            var line = raw.Trim();
            if (line.Length == 0 || line.StartsWith("#")) continue;
            Append($"{DateTime.Now:HH:mm:ss} [Bridge] > {line}");
            try { Run(line); }
            catch (Exception e) { var ie = e.InnerException ?? e; Append($"{DateTime.Now:HH:mm:ss} [BridgeError] {ie.GetType().Name}: {ie.Message}\n    {string.Join("\n    ", (ie.StackTrace ?? "").Split('\n').Take(4))}"); }
        }
    }

    static void Run(string line)
    {
        int sp = line.IndexOf(' ');
        string cmd = sp < 0 ? line : line.Substring(0, sp);
        string arg = sp < 0 ? "" : line.Substring(sp + 1).Trim();
        switch (cmd)
        {
            case "refresh": AssetDatabase.Refresh(); break;
            case "menu":
                bool ok = EditorApplication.ExecuteMenuItem(arg);
                Append($"[Bridge] menu {(ok ? "OK" : "NOT FOUND")}: {arg}");
                break;
            case "call":
                int dot = arg.LastIndexOf('.');
                string typeName = arg.Substring(0, dot), method = arg.Substring(dot + 1);
                var type = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(typeName)).FirstOrDefault(t => t != null);
                if (type == null) { Append("[BridgeError] type not found " + typeName); break; }
                var mi = type.GetMethod(method, BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
                var r = mi.Invoke(null, null);
                Append($"[Bridge] call OK {arg} -> {r}");
                break;
            case "open": EditorSceneManager.OpenScene(arg); break;
            case "save": EditorSceneManager.SaveOpenScenes(); break;
            case "play": EditorApplication.isPlaying = true; break;
            case "pause": EditorApplication.isPaused = true; break;
            case "unpause": EditorApplication.isPaused = false; break;
            case "select":
                var go = GameObject.Find(arg);
                Selection.activeGameObject = go;
                if (go) EditorGUIUtility.PingObject(go);
                Append($"[Bridge] select {(go ? "OK" : "NOT FOUND")} {arg}");
                break;
            case "selectasset":
                Selection.activeObject = AssetDatabase.LoadMainAssetAtPath(arg);
                EditorGUIUtility.PingObject(Selection.activeObject);
                break;
            case "frame":   // frame the named object (or everything) in the Scene view
                var sv = SceneView.lastActiveSceneView ?? EditorWindow.GetWindow<SceneView>();
                var target = string.IsNullOrEmpty(arg) ? null : GameObject.Find(arg);
                Bounds b = new Bounds(Vector3.zero, Vector3.one);
                bool any = false;
                foreach (var rr in (target ? target.GetComponentsInChildren<Renderer>() : UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None)))
                { if (rr is ParticleSystemRenderer) continue; if (!any) { b = rr.bounds; any = true; } else b.Encapsulate(rr.bounds); }
                sv.Frame(b, false);
                sv.Repaint();
                break;
            case "view":    // view scene | view game
                var t = arg == "game" ? typeof(Editor).Assembly.GetType("UnityEditor.GameView") : typeof(SceneView);
                EditorWindow.GetWindow(t).Focus();
                break;
            case "stats":   // stats on|off - Game view Stats overlay
                var gvType = typeof(Editor).Assembly.GetType("UnityEditor.GameView");
                var gv = EditorWindow.GetWindow(gvType);
                var f = gvType.GetField("m_Stats", BindingFlags.Instance | BindingFlags.NonPublic);
                if (f != null) { f.SetValue(gv, arg == "on"); gv.Repaint(); }
                Append($"[Bridge] stats field {(f != null ? "set" : "missing")}");
                break;
            case "sceneview":   // sceneview x y z yaw pitch size
                var a = arg.Split(' ').Select(float.Parse).ToArray();
                var sv2 = SceneView.lastActiveSceneView;
                sv2.LookAt(new Vector3(a[0], a[1], a[2]), Quaternion.Euler(a[4], a[3], 0), a[5]);
                sv2.Repaint();
                break;
            case "shot":    // shot <name> - capture the Game view (incl. IMGUI) to Shots/<name>.png
                Directory.CreateDirectory("Shots");
                ScreenCapture.CaptureScreenshot($"Shots/{arg}.png", 1);
                break;
            case "gameres": // gameres w h - fixed Game view resolution
                var wh = arg.Split(' ').Select(uint.Parse).ToArray();
                PlayModeWindow.SetCustomRenderingResolution(wh[0], wh[1], "LabShots");
                break;
            case "callarg": // callarg Type.Method stringArg
                int sp2 = arg.IndexOf(' ');
                string full = arg.Substring(0, sp2), sarg = arg.Substring(sp2 + 1);
                int dot2 = full.LastIndexOf('.');
                var type2 = AppDomain.CurrentDomain.GetAssemblies().Select(a2 => a2.GetType(full.Substring(0, dot2))).FirstOrDefault(t2 => t2 != null);
                var r2 = type2.GetMethod(full.Substring(dot2 + 1), BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic).Invoke(null, new object[] { sarg });
                Append($"[Bridge] callarg OK {arg} -> {r2}");
                break;
            case "stop": EditorApplication.isPlaying = false; break;
            default: Append("[BridgeError] unknown command " + cmd); break;
        }
    }
}
