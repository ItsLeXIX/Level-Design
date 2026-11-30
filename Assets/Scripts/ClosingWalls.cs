using UnityEngine;

// Put on an inactive GameObject. When something turns it on, the panels slide inward.
public class ClosingWalls : MonoBehaviour
{
    public Transform[] panels;    // visual wall panels (no colliders)
    public Vector3[] moveBy;      // how far each panel moves (same order as panels)
    public float speed = 0.15f;   // metres per second

    private Vector3[] targets;

    // Awake runs only once, so switching the object off and on can't set new targets
    void Awake()
    {
        targets = new Vector3[panels.Length];
        for (int i = 0; i < panels.Length; i++)
            targets[i] = panels[i].position + moveBy[i];
    }

    void Update()
    {
        for (int i = 0; i < panels.Length; i++)
            panels[i].position = Vector3.MoveTowards(panels[i].position, targets[i], speed * Time.deltaTime);
    }
}
