using UnityEngine;

// Turns a flat dancer card so it always faces the active camera (only around the vertical axis).
public class FaceCamera : MonoBehaviour
{
    void LateUpdate()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        Vector3 toCamera = cam.transform.position - transform.position;
        toCamera.y = 0;                       // ignore height, so the card stays upright
        if (toCamera.sqrMagnitude < 0.01f) return;

        transform.rotation = Quaternion.LookRotation(toCamera);
    }
}
