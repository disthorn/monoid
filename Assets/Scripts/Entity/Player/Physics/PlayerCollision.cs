using UnityEngine;
using poxynam.Input;

namespace poxynam.Player
{
    public class PlayerCollision : RaycastController
    {
        public PlayerPhysics Physics { get; private set; }
        public CollisionInfo coll;

        [SerializeField]
        private PlayerData _data;

        private PlayerInputHandler _input;

        public override void Awake()
        {
            base.Awake();

            Physics = GetComponent<PlayerPhysics>();
            _input = GetComponent<PlayerInputHandler>();
        }

        private void Start()
        {
            coll.faceDir = 1;
        }

        // X
        public void HorizontalCollisions(ref Vector2 velocity)
        {
            float dirX = coll.faceDir;
            float rayLength = Mathf.Abs(velocity.x) + _skinWidth;

            if (Mathf.Abs(velocity.x) < _skinWidth)
                rayLength = 2 * _skinWidth;

            for (int i = 0; i < _horizontalRayCount; i++)
            {
                Vector2 rayOrigin =
                    (dirX == -1) ? _raycastOrigins.bottomLeft : _raycastOrigins.bottomRight;
                rayOrigin += Vector2.up * (_horizontalRaySpacing * i);
                RaycastHit2D hit = Physics2D.Raycast(
                    rayOrigin,
                    Vector2.right * dirX,
                    rayLength,
                    _collisionMask
                );

                Debug.DrawRay(rayOrigin, Vector2.right * dirX, Color.blue);

                if (hit)
                {
                    if (hit.distance == 0)
                        continue;

                    float slopeAngle = Vector2.Angle(hit.normal, Vector2.up);

                    if (i == 0 && slopeAngle < 55)
                    {
                        if (coll.descendingSlope)
                        {
                            coll.descendingSlope = false;
                            velocity = coll.velocityOld;
                        }

                        float distanceToSlopeStart = 0;
                        if (slopeAngle != coll.slopeAngleOld)
                        {
                            distanceToSlopeStart = hit.distance - _skinWidth;
                            velocity.x -= distanceToSlopeStart * dirX;
                        }

                        ClimbSlope(ref velocity, slopeAngle, hit.normal);
                        velocity.x += distanceToSlopeStart * dirX;
                    }

                    if (!coll.climbingSlope)
                    {
                        velocity.x = (hit.distance - _skinWidth) * dirX;
                        rayLength = hit.distance;

                        if (coll.climbingSlope)
                        {
                            velocity.y =
                                Mathf.Tan(coll.slopeAngle * Mathf.Deg2Rad) * Mathf.Abs(velocity.x);
                        }

                        coll.left = dirX == -1;
                        coll.right = dirX == 1;
                    }
                }
            }
        }

        // Y
        public void VerticalCollisions(ref Vector2 velocity)
        {
            float dirY = Mathf.Sign(velocity.y);
            float rayLength = Mathf.Abs(velocity.y) + _skinWidth;

            for (int i = 0; i < _verticalRayCount; i++)
            {
                Vector2 rayOrigin =
                    (dirY == -1) ? _raycastOrigins.bottomLeft : _raycastOrigins.topLeft;

                rayOrigin += Vector2.right * (_verticalRaySpacing * i + velocity.x);

                RaycastHit2D hit = Physics2D.Raycast(
                    rayOrigin,
                    Vector2.up * dirY,
                    rayLength,
                    _collisionMask
                );

                Debug.DrawRay(rayOrigin, Vector2.up * dirY, Color.blue);

                if (hit)
                {
                    // if (hit.collider.tag == "Platform")
                    // {
                    //     coll.standingOnFallThroughPlatform = true;

                    //     if (dirY == 1 || hit.distance == 0)
                    //         continue;
                    //     if (coll.fallingThroughPlatform)
                    //         continue;
                    //     if (_input.InputY == -1)
                    //         _data.canJump = false;
                    //     else
                    //         _data.canJump = true;

                    //     if (
                    //         _input.InputY == -1 && _input.JumpInput
                    //         || _input.InputY == -1 && !_input.JumpInputStop
                    //     )
                    //     {
                    //         velocity.x = 0;
                    //         coll.fallingThroughPlatform = true;
                    //         _data.canJump = false;
                    //         Invoke("ResetFallingThroughPlatform", .05f);
                    //         continue;
                    //     }
                    // }
                    // else
                    // {
                    //     coll.standingOnFallThroughPlatform = false;
                    //     _data.canJump = true;
                    // }

                    velocity.y = (hit.distance - _skinWidth) * dirY;
                    rayLength = hit.distance;

                    if (coll.climbingSlope)
                        velocity.x =
                            velocity.y
                            / Mathf.Tan(coll.slopeAngle * Mathf.Deg2Rad)
                            * Mathf.Sign(velocity.x);

                    coll.below = dirY == -1;
                    coll.above = dirY == 1;
                }
            }

            if (coll.climbingSlope)
            {
                float directionX = Mathf.Sign(velocity.x);
                rayLength = Mathf.Abs(velocity.x) + _skinWidth;
                Vector2 rayOrigin =
                    ((directionX == -1) ? _raycastOrigins.bottomLeft : _raycastOrigins.bottomRight)
                    + Vector2.up * velocity.y;
                RaycastHit2D hit = Physics2D.Raycast(
                    rayOrigin,
                    Vector2.right * directionX,
                    rayLength,
                    _collisionMask
                );

                if (hit)
                {
                    float slopeAngle = Vector2.Angle(hit.normal, Vector2.up);
                    if (slopeAngle != coll.slopeAngle)
                    {
                        velocity.x = (hit.distance - _skinWidth) * directionX;
                        coll.slopeAngle = slopeAngle;
                        coll.slopeNormal = hit.normal;
                    }
                }
            }
        }

        void ClimbSlope(ref Vector2 velocity, float slopeAngle, Vector2 slopeNormal)
        {
            float moveDistance = Mathf.Abs(velocity.x);
            float climbVelocityY = Mathf.Sin(slopeAngle * Mathf.Deg2Rad) * moveDistance;

            if (velocity.y <= climbVelocityY)
            {
                velocity.y = climbVelocityY;
                velocity.x =
                    Mathf.Cos(slopeAngle * Mathf.Deg2Rad) * moveDistance * Mathf.Sign(velocity.x);
                coll.below = true;
                coll.climbingSlope = true;
                coll.slopeAngle = slopeAngle;
                coll.slopeNormal = slopeNormal;
            }
        }

        public void DescendSlope(ref Vector2 velocity)
        {
            RaycastHit2D maxSlopeHitLeft = Physics2D.Raycast(
                _raycastOrigins.bottomLeft,
                Vector2.down,
                Mathf.Abs(velocity.y) + _skinWidth,
                _collisionMask
            );
            RaycastHit2D maxSlopeHitRight = Physics2D.Raycast(
                _raycastOrigins.bottomRight,
                Vector2.down,
                Mathf.Abs(velocity.y) + _skinWidth,
                _collisionMask
            );

            float directionX = Mathf.Sign(velocity.x);
            Vector2 rayOrigin =
                (directionX == -1) ? _raycastOrigins.bottomRight : _raycastOrigins.bottomLeft;
            RaycastHit2D hit = Physics2D.Raycast(
                rayOrigin,
                -Vector2.up,
                Mathf.Infinity,
                _collisionMask
            );

            if (hit)
            {
                float slopeAngle = Vector2.Angle(hit.normal, Vector2.up);
                if (slopeAngle != 0)
                {
                    if (Mathf.Sign(hit.normal.x) == directionX)
                    {
                        if (
                            hit.distance - _skinWidth
                            <= Mathf.Tan(slopeAngle * Mathf.Deg2Rad) * Mathf.Abs(velocity.x)
                        )
                        {
                            float moveDistance = Mathf.Abs(velocity.x);
                            float descendmoveAmountY =
                                Mathf.Sin(slopeAngle * Mathf.Deg2Rad) * moveDistance;
                            velocity.x =
                                Mathf.Cos(slopeAngle * Mathf.Deg2Rad)
                                * moveDistance
                                * Mathf.Sign(velocity.x);
                            velocity.y -= descendmoveAmountY;

                            coll.slopeAngle = slopeAngle;
                            coll.descendingSlope = true;
                            coll.below = true;
                            coll.slopeNormal = hit.normal;
                        }
                    }
                }
            }
        }

        void ResetFallingThroughPlatform()
        {
            coll.fallingThroughPlatform = false;
        }

        [System.Serializable]
        public struct CollisionInfo
        {
            public bool above,
                below;
            public bool left,
                right;

            public bool climbingSlope;
            public bool descendingSlope;

            public float slopeAngle;
            public float slopeAngleOld;
            public Vector2 slopeNormal;
            public Vector2 velocityOld;
            public int faceDir;
            public bool fallingThroughPlatform;

            public bool standingOnFallThroughPlatform;

            public void Reset()
            {
                above = false;
                below = false;
                left = false;
                right = false;

                climbingSlope = false;
                descendingSlope = false;
                slopeNormal = Vector2.zero;

                slopeAngleOld = slopeAngle;
                slopeAngle = 0;
            }
        }
    }
}
