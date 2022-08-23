using UnityEngine;
using poxynam.Input;
using System.Collections;

namespace poxynam.Player
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField]
        private PlayerData _data;
        private PlayerInputHandler _input;
        private PlayerPhysics _physics;
        private PlayerCollision _coll;

        private bool _canMove = true;

        private bool _canLongJump = true;
        private bool _longJumpCooldown = false;

        private bool _canDash = true;
        private bool _dashCooldown = false;

        private float _hangTime = 0.1f;

        [SerializeField]
        private bool _canDoubleJump = true;

        private float _hangTimeCounter;

        private void Awake()
        {
            _input = GetComponent<PlayerInputHandler>();

            _physics = GetComponent<PlayerPhysics>();

            _coll = GetComponent<PlayerCollision>();
        }

        private void Update()
        {
            Jump();
            DoubleJump();
            LongJump();
            Dash();

            if (_coll.coll.below && _data.canLongJump)
            {
                if (!_longJumpCooldown)
                {
                    _canLongJump = true;
                }
            }

            if (_longJumpCooldown)
            {
                if (_coll.coll.left || _coll.coll.right)
                {
                    _physics.velocity.x = 0;
                }
            }

            if (_coll.coll.below && _data.canDash)
            {
                if (!_dashCooldown)
                {
                    _canDash = true;
                }
            }

            if (_dashCooldown)
            {
                if (_coll.coll.left || _coll.coll.right)
                {
                    _physics.velocity.x = 0;
                }
            }

            if (_coll.coll.below)
            {
                _canDoubleJump = true;
            }
        }

        private void FixedUpdate()
        {
            HangTime();
            CalculateVelocity();
        }

        private void Jump()
        {
            if (!_data.canJump)
                return;

            if (_input.JumpInput && _hangTimeCounter > 0)
            {
                _input.DisableJumpInput();
                _physics.velocity.y = _data.maxJumpVelocity;
                _hangTimeCounter = 0;
            }

            if (_input.JumpInputStop)
            {
                if (_physics.velocity.y > _data.maxJumpVelocity)
                {
                    _physics.velocity.y = _data.minJumpVelocity;
                }
            }
        }

        private void DoubleJump()
        {
            if (!_data.canDoubleJump)
                return;

            if (_input.JumpInput && _hangTimeCounter <= 0 && _canDoubleJump)
            {
                _input.DisableJumpInput();
                _canDoubleJump = false;
                _physics.velocity.y = _data.maxJumpVelocity;
            }
        }

        private void Dash()
        {
            if (!_data.canDash)
            {
                _input.DisableDashInput();
                _canDash = false;
                return;
            }

            if (_input.DashInput && _canDash)
            {
                _input.DisableDashInput();
                // _canMove = false;
                _canDash = false;
                _dashCooldown = true;
                StartCoroutine(DashCoroutine());
            }
        }

        private IEnumerator DashCoroutine()
        {
            int dir;

            if (_input.InputX != 0)
            {
                dir = _input.InputX;
            }
            else
            {
                dir = _coll.coll.faceDir;
            }

            _physics.useGravity = false;

            if (!_coll.coll.left || !_coll.coll.right)
            {
                _physics.velocity = new Vector2(
                    (_data.maxJumpVelocity * dir),
                    -_data.maxJumpVelocity * 0.4f
                );
            }

            yield return new WaitForSeconds(0.2f);

            _physics.useGravity = true;

            _dashCooldown = false;
            // _canMove = true;
        }

        private void LongJump()
        {
            if (!_data.canLongJump)
            {
                _input.DisableLongJumpInput();
                _canLongJump = false;
                return;
            }

            if (_input.LongJumpInput && _canLongJump)
            {
                _input.DisableLongJumpInput();
                _physics.useGravity = true;
                _canMove = false;
                _canLongJump = false;
                _longJumpCooldown = true;
                StartCoroutine(LongJumpCoroutine());
            }
        }

        private IEnumerator LongJumpCoroutine()
        {
            int dir;

            if (_input.InputX != 0)
            {
                dir = _input.InputX;
            }
            else
            {
                dir = _coll.coll.faceDir;
            }

            if (!_coll.coll.left || !_coll.coll.right)
            {
                _physics.velocity = new Vector2(
                    (_data.maxJumpVelocity * dir) * 0.75f,
                    _data.maxJumpVelocity * 0.8f
                );
            }

            yield return new WaitForSeconds(0.3f);

            _longJumpCooldown = false;
            _canMove = true;
        }

        private void HangTime()
        {
            if (_coll.coll.below)
                _hangTimeCounter = _hangTime;
            else
                _hangTimeCounter -= Time.fixedDeltaTime;
        }

        private void CalculateVelocity()
        {
            if (!_canMove)
                return;

            float targetVelocityX = _input.InputX * _data.moveSpeed;
            _physics.velocity.x = Mathf.SmoothDamp(
                _physics.velocity.x,
                targetVelocityX,
                ref _data.velocitySmoothing,
                (_coll.coll.below) ? _data.acceleration : _data.airAcceleration
            );
        }
    }
}
