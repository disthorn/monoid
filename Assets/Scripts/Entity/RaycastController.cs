using UnityEngine;

namespace poxynam
{
    public class RaycastController : MonoBehaviour
    {
        public const float _skinWidth = 0.015f;
        private const float _distBetweenRays = 0.25f;

        [SerializeField]
        protected LayerMask _collisionMask;

        protected Bounds _bounds;
        protected BoxCollider2D _bc;

        [SerializeField]
        protected int _horizontalRayCount;

        [SerializeField]
        protected int _verticalRayCount;

        protected float _horizontalRaySpacing;
        protected float _verticalRaySpacing;

        protected RaycastOrigins _raycastOrigins;

        public virtual void Awake()
        {
            _bc = GetComponent<BoxCollider2D>();
            CalculateRaySpacing();
        }

        public virtual void Update()
        {
            CalculateRaySpacing();
        }

        public void UpdateRaycastOrigins()
        {
            Bounds bounds = _bc.bounds;
            bounds.Expand(_skinWidth * -2);

            _raycastOrigins.bottomRight = new Vector2(bounds.max.x, bounds.min.y); //Defines all the raycast origin points with the provided bounds
            _raycastOrigins.bottomLeft = new Vector2(bounds.min.x, bounds.min.y);
            _raycastOrigins.topRight = new Vector2(bounds.max.x, bounds.max.y);
            _raycastOrigins.topLeft = new Vector2(bounds.min.x, bounds.max.y);
        }

        public void CalculateRaySpacing()
        {
            Bounds bounds = _bc.bounds;
            bounds.Expand(_skinWidth * -2);

            float boundsWidth = bounds.size.x;
            float boundsHeight = bounds.size.y;

            _horizontalRayCount = Mathf.Clamp(_horizontalRayCount, 2, int.MaxValue);
            _verticalRayCount = Mathf.Clamp(_verticalRayCount, 2, int.MaxValue);

            _horizontalRaySpacing = bounds.size.y / (_horizontalRayCount - 1);
            _verticalRaySpacing = bounds.size.x / (_verticalRayCount - 1);
        }

        public struct RaycastOrigins
        {
            public Vector2 topLeft,
                topRight;
            public Vector2 bottomLeft,
                bottomRight;
        }
    }
}
