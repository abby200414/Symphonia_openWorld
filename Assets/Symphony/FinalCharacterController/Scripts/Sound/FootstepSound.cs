using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FootstepSound : MonoBehaviour {
    public AudioSource footstepAudio;
    public AudioClip walkingClip;
    public AudioClip runningClip;
    public CharacterController characterController;

    public void PlayFootstep()
    {
        if (characterController.velocity.magnitude > 0.1f) // Check if the player is moving
        {
            footstepAudio.clip = Input.GetKey(KeyCode.LeftShift) ? runningClip : walkingClip;
            footstepAudio.Play();
        }
    }
}