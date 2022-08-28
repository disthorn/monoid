using UnityEngine;
using poxynam.Input;
using System.Collections;

namespace poxynam.Player
{
    public class PlayerController : MonoBehaviour
    {
        [SerializeField]
        private AudioClip _footstep;

        [SerializeField]
        private AudioClip _death;

        [SerializeField]
        private AudioClip _jump;

        [SerializeField]
        private AudioClip _longJump;

        private AudioSource _source;

        private ParticleSystem _particle;

        [SerializeField]
        private PlayerData _data;
        private PlayerPhysics _physics;
        private PlayerCollision _coll;
        private SpriteRenderer _sprite;
        private Animator _anim;

        public PlayerInputHandler Input;

        [SerializeField]
        private bool _canMove = true;

        private bool _isLongJumping;
        private bool _canLongJump = true;
        private bool _longJumpCooldown;

        private bool _canDash = true;
        private bool _dashCooldown;

        private float _hangTime = 0.15f;

        private bool _canDoubleJump = true;
        private bool _isDoubleJumping;

        private float _hangTimeCounter;

        private string _currentState;
        private const string PLAYER_IDLE = "PlayerIdle";
        private const string PLAYER_RUN = "PlayerRun";
        private const string PLAYER_JUMP = "PlayerJump";
        private const string PLAYER_FALL = "PlayerFall";
        private const string PLAYER_DEATH = "PlayerDeath";
        private const string PLAYER_SPAWN = "PlayerSpawn";

        private bool _doubleJumpDisable;
        private bool _longJumpDisable;
        private bool _dashDisable;

        private bool _animationFinished;

        public Vector2 spawnpoint;

        public bool isDying;
        public bool hasDied;

        public bool canDie = true;

        private void Awake()
        {
            Input = GetComponent<PlayerInputHandler>();

            _physics = GetComponent<PlayerPhysics>();

            _coll = GetComponent<PlayerCollision>();

            _sprite = GetComponent<SpriteRenderer>();

            _anim = GetComponent<Animator>();

            _source = GetComponent<AudioSource>();

            _particle = GetComponent<ParticleSystem>();
        }

        private void Update()
        {
            Animate();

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

            if (_coll.coll.below && !_isLongJumping)
            {
                _canMove = true;
            }

            if (isDying)
            {
                _physics.velocity = Vector2.zero;
            }

            if (!isDying)
            {
                if (_coll.coll.faceDir == 1)
                {
                    _sprite.flipX = false;
                }
                else
                {
                    _sprite.flipX = true;
                }
            }
        }

        private void FixedUpdate()
        {
            HangTime();
            CalculateVelocity();
        }

        private void Jump()
        {
            if (isDying)
            {
                Input.DisableJumpInput();
                return;
            }

            if (!_data.canJump)
                return;

            if (Input.JumpInput && _hangTimeCounter > 0)
            {
                _hangTimeCounter = 0;
                _particle.Play();
                PlaySound(_jump);
                Input.DisableJumpInput();
                _physics.useGravity = true;
                _physics.velocity.y = _data.maxJumpVelocity;
            }

            if (Input.JumpInputStop)
            {
                if (_isDoubleJumping)
                    return;

                Input.DisableJumpInputStop();

                if (_physics.velocity.y > _data.minJumpVelocity)
                {
                    _physics.velocity.y = _data.minJumpVelocity;
                }
            }
        }

        private void DoubleJump()
        {
            if (isDying)
            {
                Input.DisableJumpInput();
                return;
            }

            if (!_data.canDoubleJump || _doubleJumpDisable)
                return;

            if (Input.JumpInput && _hangTimeCounter <= 0 && _canDoubleJump)
            {
                _isDoubleJumping = true;
                Input.DisableJumpInput();
                _canDoubleJump = false;
                _physics.useGravity = true;
                _physics.velocity.y = 0f;
                _physics.velocity.y = _data.maxJumpVelocity;
                _dashDisable = true;
                _longJumpDisable = true;

                _particle.Play();
                PlaySound(_jump);
                StartCoroutine(StopDoubleJumping());
            }
        }

        private IEnumerator StopDoubleJumping()
        {
            yield return new WaitForSeconds(0.1f);

            _dashDisable = false;
            _longJumpDisable = false;

            yield return new WaitForSeconds(0.2f);
            _isDoubleJumping = false;
        }

        private void Dash()
        {
            if (isDying)
            {
                Input.DisableDashInput();
                return;
            }

            if (_dashDisable)
                return;

            if (!_data.canDash || _coll.coll.below)
            {
                Input.DisableDashInput();
                _canDash = false;
                return;
            }

            if (Input.DashInput && _canDash && !_coll.coll.below)
            {
                Input.DisableDashInput();
                // _canMove = false;
                _canDash = false;
                _dashCooldown = true;
                StartCoroutine(DashCoroutine());
            }
        }

        private IEnumerator DashCoroutine()
        {
            int dir;

            if (Input.InputX != 0)
            {
                dir = Input.InputX;
            }
            else
            {
                dir = _coll.coll.faceDir;
            }

            _doubleJumpDisable = true;
            _longJumpDisable = true;

            _physics.useGravity = false;

            if (!_coll.coll.left || !_coll.coll.right)
            {
                _physics.velocity = new Vector2((20f * dir), -20f * 0.4f);
            }

            yield return new WaitForSeconds(0.1f);

            _doubleJumpDisable = false;
            _longJumpDisable = false;

            yield return new WaitForSeconds(0.1f);

            _physics.useGravity = true;

            _dashCooldown = false;
        }

        private void LongJump()
        {
            if (isDying)
            {
                Input.DisableLongJumpInput();
                return;
            }

            if (_longJumpDisable)
                return;

            if (!_data.canLongJump)
            {
                Input.DisableLongJumpInput();
                _canLongJump = false;
                return;
            }

            if (Input.LongJumpInput && _canLongJump)
            {
                PlaySound(_longJump);
                Input.DisableLongJumpInput();
                _physics.useGravity = true;
                _canMove = false;
                _canLongJump = false;
                _longJumpCooldown = true;
                _isLongJumping = true;
                StartCoroutine(LongJumpCoroutine());
            }
        }

        private IEnumerator LongJumpCoroutine()
        {
            int dir;

            if (Input.InputX != 0)
            {
                dir = Input.InputX;
            }
            else
            {
                dir = _coll.coll.faceDir;
            }

            if (!_coll.coll.left || !_coll.coll.right)
            {
                _physics.velocity = new Vector2((20f * dir) * 0.75f, 20f * 0.8f);
            }

            _doubleJumpDisable = true;
            _dashDisable = true;

            yield return new WaitForSeconds(0.1f);
            _isLongJumping = false;

            _doubleJumpDisable = false;
            _dashDisable = false;

            yield return new WaitForSeconds(0.2f);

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
            if (isDying)
                return;

            if (!_canMove)
                return;

            float targetVelocityX = Input.InputX * _data.moveSpeed;
            _physics.velocity.x = Mathf.SmoothDamp(
                _physics.velocity.x,
                targetVelocityX,
                ref _data.velocitySmoothing,
                (_coll.coll.below) ? _data.acceleration : _data.airAcceleration
            );
        }

        private void Animate()
        {
            if (isDying)
                return;

            if (_coll.coll.below)
            {
                if (Input.InputX == 0 || _physics.velocity.x == 0)
                {
                    ChangeAnimationState(PLAYER_IDLE);
                }

                if (Input.InputX != 0 && _physics.velocity.x != 0)
                {
                    ChangeAnimationState(PLAYER_RUN);
                }
            }
            else
            {
                if (_physics.velocity.y > 0)
                    ChangeAnimationState(PLAYER_JUMP);

                if (_physics.velocity.y <= 0)
                    ChangeAnimationState(PLAYER_FALL);
            }
        }

        private void ChangeAnimationState(string newState)
        {
            if (_currentState == newState)
                return;

            _anim.Play(newState);
        }

        public void Die()
        {
            if (isDying)
                return;

            if (!canDie)
                return;

            isDying = true;
            hasDied = true;
            _physics.velocity = Vector2.zero;
            ChangeAnimationState(PLAYER_DEATH);
            PlaySound(_death);

            Invoke("Respawn", 0.3f);
            Invoke("HasDied", 5f);
            canDie = false;
            Invoke("CanDie", 1f);
        }

        private void Respawn()
        {
            transform.position = spawnpoint;
            isDying = false;
            ChangeAnimationState(PLAYER_SPAWN);
        }

        private void HasDied()
        {
            hasDied = false;
        }

        public void CanDie()
        {
            canDie = true;
        }

        private void PlaySound(AudioClip clip)
        {
            _source.PlayOneShot(clip);
        }

        public void PlayFootstep()
        {
            _source.PlayOneShot(_footstep);
        }
    }
}
