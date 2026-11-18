using UnityEngine;

/// <summary>
/// Horror-style light behaviour: steady hum with Perlin wobble, plus random brief dropouts
/// (dying fluorescent tubes, failing neon). Attach to any Light.
/// </summary>
[RequireComponent(typeof(Light))]
public class NightFlicker : MonoBehaviour
{
    [Tooltip("Amount of continuous intensity wobble (0-1).")]
    [Range(0f, 1f)] public float wobble = 0.08f;
    [Tooltip("Wobble speed.")]
    public float wobbleSpeed = 6f;
    [Tooltip("Average dropouts per second (0 = never cuts out).")]
    public float dropoutsPerSecond = 0.05f;
    [Tooltip("Dropout duration range in seconds.")]
    public Vector2 dropoutDuration = new Vector2(0.04f, 0.3f);
    [Tooltip("Intensity multiplier while dropped out.")]
    [Range(0f, 1f)] public float dropoutLevel = 0.05f;

    Light _light;
    float _baseIntensity;
    float _seed;
    float _dropoutEnd;

    void Awake()
    {
        _light = GetComponent<Light>();
        _baseIntensity = _light.intensity;
        _seed = Random.value * 100f;
    }

    void Update()
    {
        float k = 1f - wobble + wobble * 2f * Mathf.PerlinNoise(_seed, Time.time * wobbleSpeed);
        if (Time.time >= _dropoutEnd && dropoutsPerSecond > 0f && Random.value < dropoutsPerSecond * Time.deltaTime)
            _dropoutEnd = Time.time + Random.Range(dropoutDuration.x, dropoutDuration.y);
        if (Time.time < _dropoutEnd) k *= dropoutLevel;
        _light.intensity = _baseIntensity * k;
    }
}
