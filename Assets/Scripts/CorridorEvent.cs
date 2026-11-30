using System.Collections;
using UnityEngine;

// One-time corridor event. Put on a GameObject with a Box Collider (Is Trigger on).
public class CorridorEvent : MonoBehaviour
{
    public GameObject[] turnOff;         // e.g. open door leaf, clean wall, the key
    public GameObject[] turnOn;          // e.g. closed door leaf, debris pile, closing walls
    public Light[] blackoutLights;       // switched off while the swap happens
    public GameObject[] blackoutObjects;   // glowing meshes hidden during the blackout
    public float blackoutTime = 0f;      // 0 = no blackout
    public AudioSource sound;            // slam, rumble, heartbeat...
    public float shakeTime = 0f;         // 0 = no camera shake
    public float shakeStrength = 0.05f;
    public float newWalkSpeed = 0f;      // 0 = keep the current speed

    private bool used = false;

    void OnTriggerEnter(Collider other)
    {
        if (used || !other.CompareTag("Player")) return;
        used = true;
        StartCoroutine(Run(other.gameObject));
    }

    IEnumerator Run(GameObject player)
    {
        if (sound != null) sound.Play();
        if (shakeTime > 0f) StartCoroutine(Shake());

        // skip empty slots (a light that was deleted) so the event still runs
        foreach (Light light in blackoutLights)
        {
            if (light == null) continue;
            light.enabled = false;
            // also stop the light's scripts, so a flicker can't switch it back on
            foreach (MonoBehaviour script in light.GetComponents<MonoBehaviour>()) script.enabled = false;
        }
        // hide the glowing meshes
        foreach (GameObject obj in blackoutObjects) if (obj != null) obj.SetActive(false);
        yield return new WaitForSeconds(blackoutTime);

        foreach (GameObject obj in turnOff) if (obj != null) obj.SetActive(false);
        foreach (GameObject obj in turnOn) if (obj != null) obj.SetActive(true);
        foreach (Light light in blackoutLights)
        {
            if (light == null) continue;
            // scripts back first, then the light
            foreach (MonoBehaviour script in light.GetComponents<MonoBehaviour>()) script.enabled = true;
            light.enabled = true;
        }
        // show the glowing meshes again
        foreach (GameObject obj in blackoutObjects) if (obj != null) obj.SetActive(true);

        if (newWalkSpeed > 0f)
            player.GetComponent<FirstPersonController>().moveSpeed = newWalkSpeed;
    }

    IEnumerator Shake()
    {
        Transform cam = Camera.main.transform;
        Vector3 start = cam.localPosition;
        float time = 0f;
        while (time < shakeTime)
        {
            // fixed wobble pattern (no randomness, so every take looks the same)
            cam.localPosition = start + new Vector3(Mathf.Sin(time * 50f), Mathf.Sin(time * 43f), 0f) * shakeStrength;
            time += Time.deltaTime;
            yield return null;
        }
        cam.localPosition = start;
    }
}
