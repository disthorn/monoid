using System;
using UnityEngine;
using poxynam.Input;

namespace poxynam.Player
{
    public class PlayerPhysics : MonoBehaviour
    {
        public Vector2 velocity;

        public bool useGravity = true;

        private PlayerCollision _coll;
        private PlayerController _controller;

        private PlayerInputHandler _input;

        [SerializeField]
        private PlayerData _data;

        private void Awake()
        {
            if (_coll == null)
                _coll = GetComponent<PlayerCollision>();

            if (_input == null)
                _input = GetComponent<PlayerInputHandler>();

            if (_controller == null)
                _controller = GetComponent<PlayerController>();
        }

        private void Start()
        {
            CalculateGravity();
            CalculateJumpVelocity();
        }

        private void Update()
        {
            CalculateGravity();
        }

        private void FixedUpdate()
        {
            if (_controller.isDying)
                return;

            Gravity();
            Move(velocity * Time.fixedDeltaTime);
            StopGravityAccumulation();
        }

        public void Move(Vector2 velocity)
        {
            _coll.UpdateRaycastOrigins();
            _coll.coll.Reset();

            _coll.coll.velocityOld = velocity;

            if (velocity.y < 0)
                _coll.DescendSlope(ref velocity);

            if (velocity.x != 0)
                _coll.coll.faceDir = (int)Mathf.Sign(velocity.x);

            _coll.HorizontalCollisions(ref velocity);

            if (velocity.y != 0)
                _coll.VerticalCollisions(ref velocity);

            transform.Translate(velocity);
        }

        private void Gravity()
        {
            if (useGravity)
            {
                velocity.y -= _data.gravity * Time.fixedDeltaTime;
            }

            if (velocity.y < -40)
                velocity.y = -40;
        }

        private void StopGravityAccumulation()
        {
            if (_coll.coll.below || _coll.coll.above)
            {
                velocity.y = 0;
            }
        }

        private void CalculateGravity()
        {
            if (velocity.y >= 0)
            {
                _data.gravity = (2 * _data.maxJumpHeight) / Mathf.Pow(_data.timeToJumpApex, 2);
            }

            if (velocity.y < 0)
            {
                _data.gravity = (2 * _data.maxJumpHeight) / Mathf.Pow(_data.timeToJumpApex, 2) * 2f;
            }
        }

        private void CalculateJumpVelocity()
        {
            _data.maxJumpVelocity = 2 * _data.maxJumpHeight / _data.timeToJumpApex;
            _data.minJumpVelocity = Mathf.Sqrt(2 * Mathf.Abs(_data.gravity) * _data.minJumpHeight);
        }
    }
}
