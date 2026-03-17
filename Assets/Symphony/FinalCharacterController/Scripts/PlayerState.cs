using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Symphony.FinalCharacterController {
    public class PlayerState : MonoBehaviour {
        [field: SerializeField] public PlayerMovementState CurrentPlayerMovementState { get; private set; } = PlayerMovementState.Idling;
        
        public void SetPlayerMovementState(PlayerMovementState playerMovementState)
        {
            CurrentPlayerMovementState = playerMovementState;
        }
        
        public bool InGroundedState()
        {
            return IsStateGroundState(CurrentPlayerMovementState);
        }
        
        public bool IsStateGroundState(PlayerMovementState movementState)
        {
            return movementState == PlayerMovementState.Idling ||
                   movementState == PlayerMovementState.Walking ||
                   movementState == PlayerMovementState.Running ||
                   movementState == PlayerMovementState.Sprinting;
        }
    }
    public enum PlayerMovementState {
        Idling = 0,
        Walking = 1,
        Running = 2,
        Sprinting = 3,
        Jumping = 4,
        Falling = 5,
        Strafing = 6,
    }
}
