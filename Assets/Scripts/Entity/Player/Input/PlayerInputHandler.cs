using UnityEngine;
using UnityEngine.InputSystem;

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

        private const float jumpInputHoldTime = 0.12f;
        private float jumpInputStartTime;

        private Vector2 Movement()
        {
            return _inputActions.Gameplay.Movement.ReadValue<Vector2>();
        }
    }
}
