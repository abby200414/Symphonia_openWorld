using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

namespace Symphony.FinalCharacterController {
    [DefaultExecutionOrder(-2)]  // To run this script before other scripts
    public class PlayerActionsInput : MonoBehaviour, PlayerControls.IPlayerActionMapActions {

        #region Class Variable

        private PlayerLocomotionInput _playerLocomotionInput;
        private PlayerState _playerState;
        public bool AttackPressed {  get; private set; }
        public bool GatherPressed { get; private set; }
        public bool MagicPressed {  get; private set; }

        #endregion

        #region Startup

        private void Awake()
        {
            _playerLocomotionInput = GetComponent<PlayerLocomotionInput>();
            _playerState = GetComponent<PlayerState>();
        }

        private void OnEnable()
        {
            if (PlayerInputManager.Instance?.PlayerControls == null)
            {
                Debug.LogError("Player controls is not initialized - cannot enable");
                return;
            }

            PlayerInputManager.Instance.PlayerControls.PlayerActionMap.Enable();
            PlayerInputManager.Instance.PlayerControls.PlayerActionMap.SetCallbacks(this);
        }

        private void OnDisable()
        {
            if (PlayerInputManager.Instance?.PlayerControls == null)
            {
                Debug.LogError("Player controls is not initialized - cannot disable");
                return;
            }

            PlayerInputManager.Instance.PlayerControls.PlayerActionMap.Disable();
            PlayerInputManager.Instance.PlayerControls.PlayerActionMap.RemoveCallbacks(this);
        }

        #endregion

        #region Update

        private void Update()
        {
            if (_playerLocomotionInput.MovementInput != Vector2.zero ||
                _playerState.CurrentPlayerMovementState == PlayerMovementState.Jumping ||
                _playerState.CurrentPlayerMovementState == PlayerMovementState.Falling) {
                GatherPressed = false;
            }
        }

        public void SetGatherPressedFalse()
        {
            GatherPressed = false;
        }

        public void SetAttackPressedFalse()
        {
            AttackPressed = false;
        }

        public void SetMagicPressedFalse() { MagicPressed = false; }

        #endregion


        #region Input Callbacks

        public void OnAttack(InputAction.CallbackContext context)
        {
            if(!context.performed)
                return;

            AttackPressed = true;
            MagicPressed = false;
        }

        public void OnGather(InputAction.CallbackContext context)
        {
            if (!context.performed)
                return;

            GatherPressed = true;
        }

        public void OnMagic(InputAction.CallbackContext context)
        {
            if (!context.performed)
                return;

            MagicPressed = true;
            AttackPressed = false;
        }


        #endregion
    }
}

