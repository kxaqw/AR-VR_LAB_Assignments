using UnityEditor;
using UnityEditor.XR.Management;
using UnityEngine;

// Week 11: builds a desktop (macOS) player per network scene so a second, real window can join
// the Editor host as CLIENT. XR start-up is switched off for Standalone during the build only.
public static class LabBuildClients
{
    static void Build(string scene, string app)
    {
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone, "com.sharapova." + app.ToLower().Replace("_", ""));
        PlayerSettings.productName = app;
        var opts = new BuildPlayerOptions
        {
            scenes = new[] { $"Assets/Scenes/Labs/{scene}.unity" },
            locationPathName = $"Builds/{app}.app",
            target = BuildTarget.StandaloneOSX,
            targetGroup = BuildTargetGroup.Standalone,
            options = BuildOptions.None
        };
        var rep = BuildPipeline.BuildPlayer(opts);
        Debug.Log($"W11_BUILD {app} {rep.summary.result} {rep.summary.totalTime.TotalSeconds:F0}s errors={rep.summary.totalErrors}");
    }

    public static void BuildBoth()
    {
        var gs = XRGeneralSettingsPerBuildTarget.XRGeneralSettingsForBuildTarget(BuildTargetGroup.Standalone);
        bool prev = gs != null && gs.InitManagerOnStart;
        if (gs) gs.InitManagerOnStart = false;
        PlayerSettings.runInBackground = true;
        string prevName = PlayerSettings.productName;
        PlayerSettings.defaultScreenWidth = 960; PlayerSettings.defaultScreenHeight = 600;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        try
        {
            Build("Lab11_ColorSync", "Lab11_ColorSync_Client");
            Build("Lab11_SharedRoom", "Lab11_SharedRoom_Client");
        }
        finally { PlayerSettings.productName = prevName; if (gs) { gs.InitManagerOnStart = prev; EditorUtility.SetDirty(gs); } AssetDatabase.SaveAssets(); }
    }

    public static void BackToAndroid()
    {
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        Debug.Log("W11_BACK_TO_ANDROID");
    }
}
