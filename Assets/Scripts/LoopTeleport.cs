using UnityEngine;

// Put on a GameObject with a Box Collider (Is Trigger on).
// Moves the player from this copy of the level to the same spot in the next copy.
public class LoopTeleport : MonoBehaviour
{
    public Transform fromCopy;   // root of the copy this trigger is in
    public Transform toCopy;     // root of the copy the player goes to

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        CharacterController controller = other.GetComponent<CharacterController>();
        controller.enabled = false;   // a CharacterController blocks direct position changes
        other.transform.position += toCopy.position - fromCopy.position;
        controller.enabled = true;
    }
}
