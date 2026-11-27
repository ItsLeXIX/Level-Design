using UnityEngine;

// Put on a Light. Switches it on and off following a fixed pattern (seconds).
public class FlickerLight : MonoBehaviour
{
    public float[] pattern = { 0.1f, 0.05f, 0.6f, 0.08f, 1.5f, 0.1f, 0.3f, 0.05f };

    private Light lightComponent;
    private int index = 0;
    private float timer;

    void Start()
    {
        lightComponent = GetComponent<Light>();
        timer = pattern[0];
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            lightComponent.enabled = !lightComponent.enabled;
            index = (index + 1) % pattern.Length;
            timer = pattern[index];
        }
    }
}
