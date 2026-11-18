using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Quick bright "work light" mode for editing the blockout. Does not touch the post-processing
/// profile asset. Switch back with Tools/Night Lighting/Apply.
/// </summary>
public static class DayLightingPreview
{
    [MenuItem("Tools/Night Lighting/Day Preview (for editing)")]
    public static void Apply()
    {
        var sun = RenderSettings.sun;
        if (!sun)
            foreach (var l in Object.FindObjectsByType<Light>())
                if (l.type == LightType.Directional) { sun = l; break; }
        if (sun)
        {
            sun.name = "Sun";
            sun.color = new Color(1f, 0.96f, 0.88f);
            sun.intensity = 1.2f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 1f;
            sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            RenderSettings.sun = sun;
        }

        var sky = new Material(Shader.Find("Skybox/Procedural"));
        RenderSettings.skybox = sky;
        RenderSettings.ambientMode = AmbientMode.Skybox;
        RenderSettings.ambientIntensity = 1.2f;
        RenderSettings.reflectionIntensity = 1f;
        RenderSettings.fog = false;

        var root = GameObject.Find("NightLights");
        if (root) root.SetActive(false);

        var vol = Object.FindAnyObjectByType<Volume>();
        if (vol) vol.enabled = false;

        var cam = Camera.main;
        if (cam) cam.clearFlags = CameraClearFlags.Skybox;

        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene());
        Debug.Log("Day preview applied. Re-run Tools/Night Lighting/Apply to go back to night.");
    }
}
