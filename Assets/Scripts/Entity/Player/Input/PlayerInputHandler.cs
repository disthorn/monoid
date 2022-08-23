using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

namespace poxynam.Input
{
    public class PlayerInputHandler : MonoBehaviour
    {
        [SerializeField]
        private PlayerInputActions _inputActions;

        public int InputX
        {
            get { return Mathf.RoundToInt(Movement().x); }
            set { this.InputX = value; }
        }
        public int InputY
        {
            get { return Mathf.RoundToInt(Movement().y); }
            set { this.InputX = value; }
        }

        public bool JumpInput { get; private set; }
        public bool JumpInputStop { get; private set; }

        public bool DashInput { get; private set; }

        public bool LongJumpInput { get; private set; }

        private const float _jumpInputHoldTime = 0.12f;
        private float _jumpInputStartTime;

        private const float _longJumpInputHoldTime = 0.05f;
        private float _longJumpInputStartTime;

        private const float _dashInputHoldTime = 0.05f;
        private float _dashInputStartTime;

        private void Awake()
        {
            _inputActions = new PlayerInputActions();
            _inputActions.Enable();
        }

        private void OnDisable()
        {
            _inputActions.Disable();
        }

        private Vector2 Movement()
        {
            return _inputActions.Gameplay.Movement.ReadValue<Vector2>();
        }

        public void OnJumpInput(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                JumpInput = true;
                JumpInputStop = false;
                _jumpInputStartTime = Time.time;
            }
            if (context.canceled)
            {
                JumpInputStop = true;
            }
        }

        public void OnDashInput(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                DashInput = true;
                _dashInputStartTime = Time.time;
            }
        }

        public void OnLongJumpInput(InputAction.CallbackContext context)
        {
            if (context.started)
            {
                LongJumpInput = true;
                _longJumpInputStartTime = Time.time;
            }
        }

        private void Update()
        {
            JumpInputHoldTime();
            LongJumpInputHoldTime();
            DashInputHoldTime();
        }

        public void DisableJumpInput() => JumpInput = false;

        public void DisableJumpInputStop() => JumpInputStop = false;

        public void DisableDashInput() => DashInput = false;

        public void DisableLongJumpInput() => LongJumpInput = false;

        private void JumpInputHoldTime()
        {
            if (Time.time >= _jumpInputStartTime + _jumpInputHoldTime)
                JumpInput = false;
        }

        private void LongJumpInputHoldTime()
        {
            if (Time.time >= _longJumpInputStartTime + _longJumpInputHoldTime)
                LongJumpInput = false;
        }

        private void DashInputHoldTime()
        {
            if (Time.time >= _dashInputStartTime + _dashInputHoldTime)
                DashInput = false;
        }
    }
}
