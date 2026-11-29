using UnityEngine;

// Put on a Light. Slowly pulses its brightness up and down to catch the player's eye.
public class PulseLight : MonoBehaviour
{
    public float minIntensity = 10f;
    public float maxIntensity = 80f;
    public float secondsPerPulse = 2f;   // one full dim -> bright -> dim cycle

    private Light lightComponent;

    void Start()
    {
        lightComponent = GetComponent<Light>();
    }

    void Update()
    {
        // goes smoothly from 0 to 1 and back once every secondsPerPulse
        float t = (Mathf.Sin(Time.time * 2f * Mathf.PI / secondsPerPulse) + 1f) / 2f;
        lightComponent.intensity = Mathf.Lerp(minIntensity, maxIntensity, t);
    }
}
