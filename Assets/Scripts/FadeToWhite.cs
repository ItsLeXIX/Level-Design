using UnityEngine;
using UnityEngine.UI;

// Put on a GameObject with a Box Collider (Is Trigger on) in the exit doorway.
public class FadeToWhite : MonoBehaviour
{
    public Image whiteImage;     // full-screen white UI Image, alpha 0 at start
    public float fadeTime = 3f;

    private bool fading = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) fading = true;
    }

    void Update()
    {
        if (!fading) return;
        Color color = whiteImage.color;
        color.a = Mathf.MoveTowards(color.a, 1f, Time.deltaTime / fadeTime);
        whiteImage.color = color;
    }
}
