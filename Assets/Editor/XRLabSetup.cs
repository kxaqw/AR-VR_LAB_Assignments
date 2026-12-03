using System.Linq;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEditor.PackageManager.UI;
using UnityEngine;

// Project-level setup helpers for the AR/VR lab project.
public static class XRLabSetup
{
    static AddAndRemoveRequest addRequest;

    [MenuItem("XR Lab/Setup/1. Add extra packages (ProBuilder, Netcode, Playmode)")]
    public static void AddExtraPackages()
    {
        addRequest = Client.AddAndRemove(new[]
        {
            "com.unity.probuilder",
            "com.unity.netcode.gameobjects",
            "com.unity.multiplayer.playmode"
        });
        EditorApplication.update += WaitForAdd;
    }

    static void WaitForAdd()
    {
        if (addRequest == null || !addRequest.IsCompleted) return;
        EditorApplication.update -= WaitForAdd;
        if (addRequest.Status == StatusCode.Success)
            Debug.Log("XRLAB_PACKAGES_OK: " + string.Join(", ", addRequest.Result.Select(p => p.name + "@" + p.version)));
        else
            Debug.LogError("XRLAB_PACKAGES_FAIL: " + addRequest.Error.message);
    }

    [MenuItem("XR Lab/Setup/2. Import XRI samples (Starter Assets + Simulator)")]
    public static void ImportXriSamples()
    {
        var samples = Sample.FindByPackage("com.unity.xr.interaction.toolkit", "");
        foreach (var s in samples)
        {
            if (s.displayName == "Starter Assets" || s.displayName == "XR Interaction Simulator" || s.displayName == "XR Device Simulator")
            {
                bool ok = s.Import(Sample.ImportOptions.OverridePreviousImports | Sample.ImportOptions.HideImportWindow);
                Debug.Log($"XRLAB_SAMPLE {s.displayName}: {(ok ? "imported" : "FAILED")} -> {s.importPath}");
            }
        }
    }

    [MenuItem("XR Lab/Setup/4. Android + OpenXR loaders (Standalone & Android)")]
    public static void AndroidAndOpenXR()
    {
        // Remove empty duplicate "XR N" folders that the package import race left behind.
        foreach (var dir in System.IO.Directory.GetDirectories("Assets", "XR *"))
        {
            var p = dir.Replace('\\', '/');
            if (System.IO.Directory.GetFileSystemEntries(p).Length == 0) AssetDatabase.DeleteAsset(p);
        }
        if (!AssetDatabase.IsValidFolder("Assets/XR")) AssetDatabase.CreateFolder("Assets", "XR");

        UnityEditor.XR.Management.XRGeneralSettingsPerBuildTarget perTarget;
        if (!EditorBuildSettings.TryGetConfigObject("com.unity.xr.management.loader_settings", out perTarget) || perTarget == null)
        {
            perTarget = ScriptableObject.CreateInstance<UnityEditor.XR.Management.XRGeneralSettingsPerBuildTarget>();
            AssetDatabase.CreateAsset(perTarget, "Assets/XR/XRGeneralSettingsPerBuildTarget.asset");
            EditorBuildSettings.AddConfigObject("com.unity.xr.management.loader_settings", perTarget, true);
        }
        foreach (var group in new[] { BuildTargetGroup.Standalone, BuildTargetGroup.Android })
        {
            if (!perTarget.HasSettingsForBuildTarget(group)) perTarget.CreateDefaultSettingsForBuildTarget(group);
            var gs = perTarget.SettingsForBuildTarget(group);
            if (!perTarget.HasManagerSettingsForBuildTarget(group)) perTarget.CreateDefaultManagerSettingsForBuildTarget(group);
            gs.InitManagerOnStart = true;
            bool ok = UnityEditor.XR.Management.Metadata.XRPackageMetadataStore.AssignLoader(gs.AssignedSettings, "UnityEngine.XR.OpenXR.OpenXRLoader", group);
            Debug.Log($"XRLAB_OPENXR {group}: {(ok ? "assigned" : "already/failed")} loaders={string.Join(",", gs.AssignedSettings.activeLoaders.Select(l => l.name))}");
        }
        AssetDatabase.SaveAssets();
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        Debug.Log("XRLAB_ANDROID_OK target=" + EditorUserBuildSettings.activeBuildTarget);
    }

    [MenuItem("XR Lab/Setup/6. Meta Project Setup Tool - Fix All")]
    public static async void MetaFixAll()
    {
        await OVRProjectSetup.FixAllAsync(BuildTargetGroup.Android);
        await OVRProjectSetup.FixAllAsync(BuildTargetGroup.Standalone);
        Debug.Log("XRLAB_META_FIXALL_DONE");
    }

    // Week 7/10 need Scene + Spatial Anchor permissions in the Quest manifest; passthrough for Week 10.
    public static void QuestFeatures()
    {
        var cfg = OVRProjectConfig.CachedProjectConfig;
        cfg.anchorSupport = OVRProjectConfig.AnchorSupport.Enabled;
        cfg.sceneSupport = OVRProjectConfig.FeatureSupport.Supported;
        cfg.insightPassthroughSupport = OVRProjectConfig.FeatureSupport.Supported;
        OVRProjectConfig.CommitProjectConfig(cfg);
        Debug.Log("XRLAB_QUEST_FEATURES_OK anchors+scene+passthrough");
    }

    public static void RestartEditor() => EditorApplication.OpenProject(System.IO.Directory.GetCurrentDirectory());
    public static void QuitEditor() { UnityEditor.SceneManagement.EditorSceneManager.SaveOpenScenes(); EditorApplication.Exit(0); }

    [MenuItem("XR Lab/Setup/5. Import TMP Essential Resources")]
    public static void ImportTMP()
    {
        TMPro.TMP_PackageResourceImporter.ImportResources(true, false, false);
        Debug.Log("XRLAB_TMP_IMPORT_STARTED");
    }

    [MenuItem("XR Lab/Setup/3. Active Input Handling = Both")]
    public static void InputBoth()
    {
        var ps = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset").FirstOrDefault();
        var so = new SerializedObject(ps);
        var prop = so.FindProperty("activeInputHandler");
        prop.intValue = 2;
        so.ApplyModifiedPropertiesWithoutUndo();
        AssetDatabase.SaveAssets();
        Debug.Log("XRLAB_INPUT_BOTH_OK (restart the Editor to apply)");
    }
}
