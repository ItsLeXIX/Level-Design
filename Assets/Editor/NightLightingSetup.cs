using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

/// <summary>
/// Converts the active scene to a dark, horror night mood and adds real lights to emissive props
/// (LEDs, lamps, neon, screens...). Idempotent: re-running rebuilds the "NightLights" group.
/// Menu: Tools/Night Lighting/Apply
/// </summary>
public static class NightLightingSetup
{
    const string RootName = "NightLights";
    const float IntensityScale = 2.6f, RangeScale = 1.35f;
    const string SkyPath = "Assets/Settings/Night_Skybox.mat";

    enum Facing { None, TowardInterior, Down }

    struct Rule
    {
        public string match;           // name prefix
        public Color color;
        public float intensity, range;
        public Facing facing;
        public float offset;           // metres off the surface
        public float flicker;          // dropouts/second, 0 = steady, <0 = no NightFlicker at all
        public LightType type;
        public float spot;
    }

    static Rule R(string m, Color c, float i, float r, Facing f, float off, float fl, LightType t = LightType.Point, float spot = 70f)
        => new Rule { match = m, color = c, intensity = i, range = r, facing = f, offset = off, flicker = fl, type = t, spot = spot };

    static List<Rule> Rules()
    {
        var sickly   = new Color(0.72f, 0.95f, 0.80f);   // greenish fluorescent
        var warm     = new Color(1.00f, 0.55f, 0.20f);   // old tungsten lamp
        var exitGrn  = new Color(0.10f, 1.00f, 0.35f);
        var screenBl = new Color(0.35f, 0.55f, 1.00f);
        var fridge   = new Color(0.70f, 0.85f, 1.00f);
        var red      = new Color(1.00f, 0.08f, 0.06f);
        var magenta  = new Color(1.00f, 0.10f, 0.55f);
        var cyan     = new Color(0.10f, 0.85f, 1.00f);
        var ledRed   = new Color(1.00f, 0.10f, 0.05f);

        return new List<Rule>
        {
            // Ceiling fluorescent tubes: sickly, dying
            R("SM_Prop_Lighting_Tube_01_Light_01", sickly, 2.2f, 7f, Facing.Down, 0.3f, 0.10f),
            // Stage rigs: dim red
            R("SM_Prop_Light_Stage_04_Light_01", red, 3.0f, 9f, Facing.Down, 0.3f, 0.03f, LightType.Spot, 80f),
            R("SM_Prop_Light_Stage_03_Ball_01",  red, 2.0f, 8f, Facing.Down, 0.3f, 0.03f, LightType.Spot, 80f),
            // Lamps
            R("SM_Prop_Floor_Light_01", warm, 2.0f, 6f, Facing.None, 0.9f, 0.04f),
            R("SM_Prop_Floor_Light_02", warm, 2.0f, 6f, Facing.None, 0.9f, 0.04f),
            // Emergency exit signs / escape sign
            R("SM_Prop_Exit_Sign_01", exitGrn, 1.4f, 5f, Facing.TowardInterior, 0.4f, -1f),
            R("SM_Prop_Sign_Escape_01", exitGrn, 1.2f, 4.5f, Facing.TowardInterior, 0.4f, -1f),
            // Neon shapes + wall signs: unstable
            R("SM_Prop_Neon_Shape_01", magenta, 2.2f, 5f, Facing.TowardInterior, 0.5f, 0.15f),
            R("SM_Prop_Neon_Shape_02", cyan,    2.2f, 5f, Facing.TowardInterior, 0.5f, 0.12f),
            R("SM_Prop_Neon_Shape_03", red,     2.2f, 5f, Facing.TowardInterior, 0.5f, 0.20f),
            R("SM_Prop_Neon_Shape_04", magenta, 2.2f, 5f, Facing.TowardInterior, 0.5f, 0.10f),
            R("SM_Prop_Neon_Shape_05", cyan,    2.2f, 5f, Facing.TowardInterior, 0.5f, 0.15f),
            R("SM_Prop_Neon_Shape_06", red,     2.2f, 5f, Facing.TowardInterior, 0.5f, 0.12f),
            R("SM_Prop_Neon_Shape_07", magenta, 2.2f, 5f, Facing.TowardInterior, 0.5f, 0.18f),
            R("SM_Prop_Neon_Shape_08", cyan,    2.2f, 5f, Facing.TowardInterior, 0.5f, 0.10f),
            R("SM_Prop_Sign_Club",           magenta, 2.5f, 6f, Facing.TowardInterior, 0.6f, 0.25f),
            R("SM_Prop_Sign_Bar",            red,     2.0f, 5f, Facing.TowardInterior, 0.6f, 0.10f),
            R("SM_Prop_Sign_Flamingo",       magenta, 2.0f, 5f, Facing.TowardInterior, 0.6f, 0.10f),
            R("SM_Prop_Sign_Pink",           magenta, 2.0f, 5f, Facing.TowardInterior, 0.6f, 0.10f),
            R("SM_Prop_Sign_Syncola",        red,     2.0f, 5f, Facing.TowardInterior, 0.6f, 0.08f),
            R("SM_Prop_Sign_Neuroland",      cyan,    2.0f, 5f, Facing.TowardInterior, 0.6f, 0.15f),
            R("SM_Prop_Sign_Diamond_Hands",  cyan,    1.8f, 5f, Facing.TowardInterior, 0.6f, 0.10f),
            R("SM_Prop_Sign_White_Cloud",    screenBl,1.8f, 5f, Facing.TowardInterior, 0.6f, 0.10f),
            R("SM_Prop_Sign_Toilet",         exitGrn, 0.6f, 2.5f, Facing.TowardInterior, 0.3f, -1f),
            // Screens
            R("SM_Prop_Screen_01", screenBl, 1.6f, 4.5f, Facing.TowardInterior, 0.5f, 0.05f),
            R("SM_Prop_Screen_02", screenBl, 1.6f, 4.5f, Facing.TowardInterior, 0.5f, 0.05f),
            R("SM_Prop_TV_01",     screenBl, 1.6f, 4.5f, Facing.TowardInterior, 0.5f, 0.12f),
            R("SM_Prop_Display_Board_01", screenBl, 1.2f, 4f, Facing.TowardInterior, 0.5f, 0.05f),
            R("SM_Prop_DJ_Turntable_02_Screen_01", screenBl, 0.9f, 3f, Facing.None, 0.3f, 0.05f),
            // Jukebox + fridges (hum / cold light)
            R("SM_Prop_Jukebox_01", new Color(1f, 0.45f, 0.15f), 2.0f, 5f, Facing.TowardInterior, 0.5f, 0.06f),
            R("SM_Prop_Drinks_Fridge_01", fridge, 1.6f, 4f, Facing.TowardInterior, 0.5f, 0.08f),
            R("SM_Prop_Drinks_Fridge_02", fridge, 1.6f, 4f, Facing.TowardInterior, 0.5f, 0.08f),
            // Little red status LEDs on machines
            R("SM_Prop_Receipt_Machine_01", ledRed, 0.5f, 2f, Facing.None, 0.2f, -1f),
            R("SM_Prop_Card_Machine_01",    exitGrn, 0.4f, 1.8f, Facing.None, 0.2f, -1f),
            R("SM_Prop_Cash_Register_01",   exitGrn, 0.5f, 2f, Facing.None, 0.3f, -1f),
            R("SM_Prop_Cash_Register_02",   exitGrn, 0.5f, 2f, Facing.None, 0.3f, -1f),
            R("SM_Prop_DJ_Deck_01",         ledRed, 0.7f, 2.5f, Facing.None, 0.3f, 0.03f),
            R("SM_Prop_Speaker_Large_01",   ledRed, 0.5f, 2.5f, Facing.None, 0.4f, -1f),
            R("SM_Prop_Disco_Ball_01",      cyan,   1.5f, 6f, Facing.Down, 0.2f, 0.15f),
        };
    }

    static string Clean(string n)
    {
        int i = n.IndexOf(" (");
        return i > 0 ? n.Substring(0, i) : n;
    }

    [MenuItem("Tools/Night Lighting/Apply")]
    public static string Apply()
    {
        var sb = new StringBuilder();
        var scene = SceneManager.GetActiveScene();

        // ---------- environment ----------
        var moon = FindSun();
        if (moon)
        {
            moon.color = new Color(0.35f, 0.45f, 0.85f);
            moon.intensity = 0.25f;
            moon.shadows = LightShadows.Soft;
            moon.shadowStrength = 0.9f;
            moon.transform.rotation = Quaternion.Euler(38f, 200f, 0f);
            moon.name = "Moonlight";
        }

        var sky = AssetDatabase.LoadAssetAtPath<Material>(SkyPath);
        if (!sky)
        {
            sky = new Material(Shader.Find("Skybox/Procedural"));
            AssetDatabase.CreateAsset(sky, SkyPath);
        }
        sky.SetFloat("_SunSize", 0f);
        sky.SetFloat("_SunSizeConvergence", 5f);
        sky.SetFloat("_AtmosphereThickness", 0.25f);
        sky.SetColor("_SkyTint", new Color(0.02f, 0.03f, 0.08f));
        sky.SetColor("_GroundColor", new Color(0.005f, 0.006f, 0.01f));
        sky.SetFloat("_Exposure", 0.2f);
        EditorUtility.SetDirty(sky);

        RenderSettings.skybox = sky;
        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = new Color(0.045f, 0.055f, 0.095f);
        RenderSettings.ambientIntensity = 1f;
        RenderSettings.defaultReflectionMode = DefaultReflectionMode.Skybox;
        RenderSettings.reflectionIntensity = 0.25f;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.fogDensity = 0.025f;
        RenderSettings.fogColor = new Color(0.025f, 0.03f, 0.04f);

        var cam = Camera.main;
        if (cam)
        {
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
        }

        // ---------- post processing ----------
        var vol = Object.FindAnyObjectByType<Volume>();
        if (vol && vol.sharedProfile)
        {
            var p = vol.sharedProfile;
            if (p.TryGet(out Tonemapping tm)) { tm.mode.Override(TonemappingMode.ACES); }

            var ca = GetOrAdd<ColorAdjustments>(p);
            ca.postExposure.Override(0.2f);
            ca.contrast.Override(18f);
            ca.saturation.Override(-22f);
            ca.colorFilter.Override(new Color(0.82f, 0.9f, 1f));

            var v = GetOrAdd<Vignette>(p);
            v.intensity.Override(0.5f);
            v.smoothness.Override(0.45f);
            v.color.Override(Color.black);

            var b = GetOrAdd<Bloom>(p);
            b.threshold.Override(0.85f);
            b.intensity.Override(1.6f);
            b.scatter.Override(0.7f);

            var fg = GetOrAdd<FilmGrain>(p);
            fg.type.Override(FilmGrainLookup.Thin2);
            fg.intensity.Override(0.35f);
            fg.response.Override(0.8f);

            var chr = GetOrAdd<ChromaticAberration>(p);
            chr.intensity.Override(0.12f);

            if (p.TryGet(out MotionBlur mb)) mb.active = false; // blur hurts dark-scene readability
            EditorUtility.SetDirty(p);
        }

        // ---------- object lights ----------
        var old = GameObject.Find(RootName);
        if (old) Object.DestroyImmediate(old);
        var root = new GameObject(RootName);
        SceneManager.MoveGameObjectToScene(root, scene);

        var rules = Rules();
        var all = Object.FindObjectsByType<MeshRenderer>();
        Vector3 centre = Vector3.zero; int n = 0;
        foreach (var r in all) if (r.name.StartsWith("SM_Bld_Base_Floor") || r.name.StartsWith("SM_Bld_Floor")) { centre += r.bounds.center; n++; }
        if (n > 0) centre /= n; else if (cam) centre = cam.transform.position;

        int count = 0;
        var perRule = new SortedDictionary<string, int>();
        var placed = new List<Vector3>();
        foreach (var r in all)
        {
            string nm = Clean(r.name);
            if (nm.Contains("_Glass") || nm.Contains("_Slider") || nm.Contains("_Arm_") || nm.Contains("_Table_") || nm.Contains("Bracket") || nm.Contains("_Door_") || nm.Contains("_Insert_")) continue;
            Rule? hit = null;
            foreach (var rule in rules) if (nm.StartsWith(rule.match)) { hit = rule; break; }
            if (hit == null) continue;
            var ru = hit.Value;

            Vector3 pos = r.bounds.center;
            Vector3 dir = Vector3.down;
            switch (ru.facing)
            {
                case Facing.Down: pos += Vector3.down * (r.bounds.extents.y + ru.offset); break;
                case Facing.TowardInterior:
                    {
                        Vector3 f = r.transform.forward; f.y = 0;
                        if (f.sqrMagnitude < 0.01f) f = r.transform.right;
                        f.Normalize();
                        Vector3 toC = centre - pos; toC.y = 0;
                        if (Vector3.Dot(f, toC) < 0) f = -f;
                        pos += f * ru.offset; dir = f; break;
                    }
                default: pos += Vector3.up * ru.offset; break;
            }
            // avoid stacking duplicates from multi-mesh props
            bool dup = false;
            foreach (var q in placed) if ((q - pos).sqrMagnitude < 0.25f) { dup = true; break; }
            if (dup) continue;
            placed.Add(pos);

            var go = new GameObject("L_" + nm);
            go.transform.SetParent(root.transform, true);
            go.transform.position = pos;
            if (ru.type == LightType.Spot) go.transform.rotation = Quaternion.LookRotation(Vector3.down);
            var l = go.AddComponent<Light>();
            l.type = ru.type;
            l.color = ru.color;
            l.intensity = ru.intensity * IntensityScale;
            l.range = ru.range * RangeScale;
            if (ru.type == LightType.Spot) { l.spotAngle = ru.spot; l.innerSpotAngle = ru.spot * 0.5f; }
            l.shadows = LightShadows.None;
            l.lightmapBakeType = LightmapBakeType.Realtime;
            if (ru.flicker >= 0f)
            {
                var f = go.AddComponent<NightFlicker>();
                f.dropoutsPerSecond = ru.flicker;
                f.wobble = ru.flicker > 0.08f ? 0.18f : 0.06f;
            }
            count++;
            perRule[ru.match] = perRule.ContainsKey(ru.match) ? perRule[ru.match] + 1 : 1;
        }

        EditorSceneManager.MarkSceneDirty(scene);
        sb.AppendLine("Created " + count + " lights under '" + RootName + "'. Interior centre " + centre);
        foreach (var kv in perRule) sb.AppendLine("  " + kv.Value + " x " + kv.Key);
        AssetDatabase.SaveAssets();
        return sb.ToString();
    }

    static Light FindSun()
    {
        if (RenderSettings.sun) return RenderSettings.sun;
        foreach (var l in Object.FindObjectsByType<Light>()) if (l.type == LightType.Directional) return l;
        return null;
    }

    static T GetOrAdd<T>(VolumeProfile p) where T : VolumeComponent
    {
        if (!p.TryGet(out T c)) c = p.Add<T>(true);
        c.active = true;
        return c;
    }
}
