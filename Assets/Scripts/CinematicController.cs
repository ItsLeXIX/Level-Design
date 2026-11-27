using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;

// Plays the opening cinematic, waits for E, then gives control to the player.
public class CinematicController : MonoBehaviour
{
    public PlayableDirector director;     // the opening Timeline
    public GameObject cinematicCamera;    // camera the Timeline moves
    public GameObject playerCamera;       // the player's normal camera (Main Camera)
    public GameObject pressEPrompt;       // "Press E" text
    public Transform playerStart;         // PlayerStart_Copy1 on copy 1's dance floor

    private CharacterController controller;
    private FirstPersonController movement;
    private bool waitingForE = false;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        movement = GetComponent<FirstPersonController>();

        // the player can't move while the cinematic plays
        controller.enabled = false;
        movement.enabled = false;
        playerCamera.SetActive(false);
        cinematicCamera.SetActive(true);
        pressEPrompt.SetActive(false);

        director.Play();
    }

    // Called by a Timeline signal when the pills are in view
    public void ShowPressE()
    {
        director.Pause();
        pressEPrompt.SetActive(true);
        waitingForE = true;
    }

    // Called by the Player Input component when the "Interact" action (E) happens
    void OnInteract(InputValue value)
    {
        if (!waitingForE) return;
        waitingForE = false;
        pressEPrompt.SetActive(false);
        director.Resume();
    }

    // Called by a Timeline signal while the screen is black after the strobe
    public void EndCinematic()
    {
        cinematicCamera.SetActive(false);
        transform.SetPositionAndRotation(playerStart.position, playerStart.rotation);
        playerCamera.SetActive(true);
        controller.enabled = true;
        movement.enabled = true;
    }
}
