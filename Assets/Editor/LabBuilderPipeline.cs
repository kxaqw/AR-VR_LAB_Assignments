using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.ProBuilder;
using UnityEngine.ProBuilder.MeshOperations;

public static partial class LabBuilder
{
    const string CrateObj = "Assets/Models/Crate_cm.obj";

    // Week 2 Session 2, Task 1 (ProBuilder fallback): model a bevelled crate from a primitive,
    // then export it the way a DCC tool would — in CENTIMETRES — so the import step has a real
    // unit mismatch to fix.
    [MenuItem("XR Lab/Build/Week 2 - Model crate in ProBuilder + export OBJ (cm)")]
    public static void ModelCrate()
    {
        var pb = ShapeGenerator.GenerateCube(PivotLocation.FirstVertex, new Vector3(0.5f, 0.5f, 0.5f));
        pb.gameObject.name = "Crate_ProBuilder";
        try
        {
            var edges = pb.faces.SelectMany(f => f.edges).Distinct().ToList();
            Bevel.BevelEdges(pb, edges, 0.03f);
            pb.ToMesh(); pb.Refresh();
        }
        catch (System.Exception e) { Debug.LogWarning("Bevel skipped: " + e.Message); }

        var mesh = pb.GetComponent<MeshFilter>().sharedMesh;
        var b = mesh.bounds;
        var sb = new StringBuilder("# Crate exported from ProBuilder, units = centimetres\n");
        var ci = CultureInfo.InvariantCulture;
        foreach (var v in mesh.vertices)
        {
            var p = (v - new Vector3(b.center.x, b.min.y, b.center.z)) * 100f;   // pivot at bottom centre, cm
            sb.AppendLine(string.Format(ci, "v {0:F4} {1:F4} {2:F4}", -p.x, p.y, p.z));
        }
        foreach (var n in mesh.normals) sb.AppendLine(string.Format(ci, "vn {0:F4} {1:F4} {2:F4}", -n.x, n.y, n.z));
        var tris = mesh.triangles;
        for (int i = 0; i < tris.Length; i += 3)
        {
            int a = tris[i] + 1, c = tris[i + 1] + 1, d = tris[i + 2] + 1;
            sb.AppendLine($"f {a}//{a} {d}//{d} {c}//{c}");
        }
        int vcount = mesh.vertexCount;
        EnsureDir("Assets/Models");
        File.WriteAllText(CrateObj, sb.ToString());
        Object.DestroyImmediate(pb.gameObject);
        AssetDatabase.ImportAsset(CrateObj);
        var imp = (ModelImporter)AssetImporter.GetAtPath(CrateObj);
        Debug.Log($"W2_EXPORT crate verts={vcount} sizeCm={(b.size * 100f)} imported ScaleFactor={imp.globalScale}");
    }

    public static void SetCrateScaleFactor(float f)
    {
        var imp = (ModelImporter)AssetImporter.GetAtPath(CrateObj);
        imp.globalScale = f;
        imp.SaveAndReimport();
        Debug.Log($"W2_SCALEFACTOR {f}");
    }
    public static void CrateScale001() => SetCrateScaleFactor(0.01f);
    public static void CrateScale1() => SetCrateScaleFactor(1f);

    [MenuItem("XR Lab/Build/Week 2 - Lab2_AssetPipeline")]
    public static void BuildWeek2Pipeline()
    {
        if (!File.Exists(CrateObj)) ModelCrate();
        var s = UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.DefaultGameObjects);
        Camera.main.transform.SetPositionAndRotation(new Vector3(1.6f, 1.7f, -2.4f), Quaternion.Euler(22, -32, 0));
        Floor();
        Table(Vector3.zero);
        var model = AssetDatabase.LoadAssetAtPath<GameObject>(CrateObj);
        var inst = (GameObject)PrefabUtility.InstantiatePrefab(model);
        inst.name = "Crate";
        foreach (var r in inst.GetComponentsInChildren<Renderer>()) r.sharedMaterial = Mat("Crate", new Color(0.75f, 0.5f, 0.25f));
        EnsureDir(PrefabDir);
        var prefab = PrefabUtility.SaveAsPrefabAssetAndConnect(inst, $"{PrefabDir}/Crate.prefab", InteractionMode.AutomatedAction);
        inst.transform.position = new Vector3(0.3f, 0.775f, 0f);   // on top of the TableTop
        SaveScene(s, "Lab2_AssetPipeline");
    }
}
