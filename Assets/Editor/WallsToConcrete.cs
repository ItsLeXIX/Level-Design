using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Swaps the material on every wall and door-frame renderer in the open scene to a concrete material.
/// Glass slots are left alone. Undo-able with Ctrl+Z.
/// Menu: Tools/Walls To Concrete
/// </summary>
public static class WallsToConcrete
{
    const string ConcretePath = "Assets/PolygonNightclubs/Materials/Walls_Floors/Concrete_01.mat";

    // Name prefixes of renderers to convert (wall pieces and door frames, not door leaves/props).
    static readonly string[] Prefixes =
    {
        "SM_Bld_Base_Wall",      // walls, half walls, wall-with-door-opening
        "SM_Bld_Wall_",          // wall trims / pillars
        "SM_Bld_Base_Door",      // door frames
    };

    [MenuItem("Tools/Walls To Concrete")]
    public static void Apply()
    {
        var concrete = AssetDatabase.LoadAssetAtPath<Material>(ConcretePath);
        if (!concrete) { Debug.LogError("Concrete material not found: " + ConcretePath); return; }

        int renderers = 0, slots = 0;
        var sb = new StringBuilder();
        foreach (var r in Object.FindObjectsByType<MeshRenderer>())
        {
            string n = r.name; int i = n.IndexOf(" ("); if (i > 0) n = n.Substring(0, i);
            bool hit = false;
            foreach (var p in Prefixes) if (n.StartsWith(p)) { hit = true; break; }
            if (!hit) continue;

            var mats = r.sharedMaterials;
            bool changed = false;
            for (int s = 0; s < mats.Length; s++)
            {
                if (mats[s] && mats[s].name.ToLower().Contains("glass")) continue;
                if (mats[s] == concrete) continue;
                mats[s] = concrete; changed = true; slots++;
            }
            if (!changed) continue;
            Undo.RecordObject(r, "Walls To Concrete");
            r.sharedMaterials = mats;
            EditorUtility.SetDirty(r);
            renderers++;
        }
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Walls To Concrete: changed " + slots + " material slots on " + renderers + " renderers.");
    }
}
