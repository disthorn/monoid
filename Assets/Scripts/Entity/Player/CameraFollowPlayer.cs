using UnityEngine;

namespace poxynam.Player
{
    public class CameraFollowPlayer : MonoBehaviour
    {
        private GameObject _target;
        private PlayerController _controller;
        private BoxCollider2D _bc;

        [Header("Focus Area")]
        private FocusArea _focusArea;
        private Vector2 _focusAreaSize = new Vector2(4, 6);

        [Header("Look Ahead")]
        private bool _lookAheadStopped;
        private float _targetLookAheadX;
        private float _currentLookAheadX;
        private float _lookAheadDirX;
        private float _lookAheadDistX = 3f;
        private float _verticalOffset = 2f;

        [Header("Smoothing")]
        private float _smoothLookVelocityX;
        private float _smoothVelocityY;
        private float _lookSmoothTimeX = 0.4f;
        private float _verticalSmoothTime = 0.3f;

        [Header("Bounds")]
        [SerializeField]
        private float _rightBound;

        [SerializeField]
        private float _leftBound;

        [SerializeField]
        private float _topBound,
            _bottomBound;

        private void Start()
        {
            if (GameObject.FindGameObjectWithTag("Player") == null)
                return;

            if (_target == null)
                _target = GameObject.FindGameObjectWithTag("Player");

            if (_target != null && _controller == null)
                _controller = GameObject
                    .FindGameObjectWithTag("Player")
                    .GetComponent<PlayerController>();

            if (_bc == null && _target != null)
                _bc = _target.GetComponent<BoxCollider2D>();

            if (_bc != null)
                _focusArea = new FocusArea(_bc.bounds, _focusAreaSize);

            if (_target != null)
            {
                if (_target.transform.position.y >= transform.position.y)
                    transform.localPosition = new Vector2(
                        transform.localPosition.x,
                        _target.transform.position.y + 4f
                    );
            }
        }

        /// <summary>
        /// Updates the camera position
        /// </summary>
        private void Update()
        {
            if (_target != null && _bc != null)
            {
                _focusArea.Update(_bc.bounds);

                Vector2 focusPosition = _focusArea.center + Vector2.up * _verticalOffset;

                if (_focusArea.velocity.x != 0)
                {
                    _lookAheadDirX = Mathf.Sign(_focusArea.velocity.x);
                    if (
                        Mathf.Sign(_controller.Input.InputX) == Mathf.Sign(_focusArea.velocity.x)
                        && _controller.Input.InputX != 0
                    )
                    {
                        _lookAheadStopped = false;
                        _targetLookAheadX = _lookAheadDirX * _lookAheadDistX;
                    }
                    else
                    {
                        if (!_lookAheadStopped)
                        {
                            _lookAheadStopped = true;
                            _targetLookAheadX =
                                _currentLookAheadX
                                + (_lookAheadDirX * _lookAheadDistX - _currentLookAheadX) / 4;
                        }
                    }
                }

                _currentLookAheadX = Mathf.SmoothDamp(
                    _currentLookAheadX,
                    _targetLookAheadX,
                    ref _smoothLookVelocityX,
                    _lookSmoothTimeX
                );

                focusPosition.y = Mathf.SmoothDamp(
                    transform.localPosition.y,
                    focusPosition.y,
                    ref _smoothVelocityY,
                    _verticalSmoothTime
                );
                focusPosition += Vector2.right * _currentLookAheadX;

                transform.localPosition = (Vector3)focusPosition + Vector3.forward * -10;

                transform.localPosition = new Vector3(
                    Mathf.Clamp(transform.localPosition.x, _leftBound, _rightBound),
                    Mathf.Clamp(transform.localPosition.y, _bottomBound, _topBound),
                    transform.localPosition.z
                );
            }
        }

        /// <summary>
        /// Struct for a deadzone in the camera
        /// </summary>
        struct FocusArea
        {
            public Vector2 center;
            public Vector2 velocity;
            float left,
                right;
            float top,
                bottom;

            public FocusArea(Bounds targetBounds, Vector2 size)
            {
                left = targetBounds.center.x - size.x / 2; //Gets the focus area bounds
                right = targetBounds.center.x + size.x / 2;
                bottom = targetBounds.min.y;
                top = targetBounds.min.y + size.y;

                velocity = Vector2.zero;
                center = new Vector2((left + right) / 2, (top + bottom) / 2);
            }

            /// <summary>
            /// Moves the focus area when the player moves
            /// </summary>
            public void Update(Bounds targetBounds)
            {
                float shiftX = 0;
                if (targetBounds.min.x < left)
                    shiftX = targetBounds.min.x - left;
                else if (targetBounds.max.x > right)
                    shiftX = targetBounds.max.x - right;

                left += shiftX;
                right += shiftX;

                float shiftY = 0;
                if (targetBounds.min.y < bottom)
                    shiftY = targetBounds.min.y - bottom;
                else if (targetBounds.max.y > top)
                    shiftY = targetBounds.max.y - top;

                bottom += shiftY;
                top += shiftY;

                center = new Vector2((left + right) / 2, (top + bottom) / 2);
                velocity = new Vector2(shiftX, shiftY);
            }
        }

        /// <summary>
        /// Draws the deadzone as a box
        /// </summary>
        private void OnDrawGizmos()
        {
            Gizmos.color = new Color(1, 1, 0, .5f);
            Gizmos.DrawCube(_focusArea.center, _focusAreaSize);

            Gizmos.color = new Color(1, 0, 1, .5f);
            Gizmos.DrawLine(
                new Vector2(_rightBound, _topBound),
                new Vector2(_rightBound, _bottomBound)
            );
            Gizmos.DrawLine(
                new Vector2(_leftBound, _topBound),
                new Vector2(_rightBound, _topBound)
            );
            Gizmos.DrawLine(
                new Vector2(_rightBound, _bottomBound),
                new Vector2(_leftBound, _bottomBound)
            );
            Gizmos.DrawLine(
                new Vector2(_leftBound, _bottomBound),
                new Vector2(_leftBound, _topBound)
            );
        }
    }
}
