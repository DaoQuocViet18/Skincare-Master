using UnityEngine;
using Game.Systems.Interaction;
namespace Game.Gameplay.Weapons
{
    [RequireComponent(typeof(Collider2D), typeof(Rigidbody2D))]
    public class SurfaceEraser : MonoBehaviour
    {
        [Header("Settings")]

        [SerializeField] private float _defaultFallbackRadius = 0.5f;
        
        [Header("Smoothing")]
        [Tooltip("İnterpolasyon için minimum mesafe (dünya birimi).")]


        private Collider2D _myCollider;
        private Vector3 _lastPosition;
        private bool _hasLastPosition;
        
        private System.Collections.Generic.List<IScratchable> _activeSurfaces = new System.Collections.Generic.List<IScratchable>();
        private Collider2D[] _overlapResults = new Collider2D[16];

        private void Awake()
        {
            _myCollider = GetComponent<Collider2D>();
        }
        
        private void OnEnable()
        {
            _hasLastPosition = false;
            _activeSurfaces.Clear();
        }

        private void OnDisable()
        {
            _activeSurfaces.Clear();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            IScratchable scratchable = other.GetComponent<IScratchable>();
            if (scratchable != null && !_activeSurfaces.Contains(scratchable))
            {
                _activeSurfaces.Add(scratchable);
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            IScratchable scratchable = other.GetComponent<IScratchable>();
            if (scratchable != null)
            {
                _activeSurfaces.Remove(scratchable);
            }
        }

        private void Update()
        {
            if (_activeSurfaces.Count == 0)
            {
                 if (_myCollider != null)
                 {
                     int count = _myCollider.Overlap(new ContactFilter2D().NoFilter(), _overlapResults);
                     for (int i = 0; i < count; i++)
                     {
                         IScratchable scratchable = _overlapResults[i].GetComponent<IScratchable>();
                         if (scratchable != null && !_activeSurfaces.Contains(scratchable))
                         {
                             _activeSurfaces.Add(scratchable);
                         }
                     }
                 }
                 
                 if (_activeSurfaces.Count == 0)
                 {
                     Collider2D hit = Physics2D.OverlapCircle(transform.position, 0.5f, -1); 
                     if (hit != null)
                     {
                        IScratchable scratchable = hit.GetComponent<IScratchable>();
                        if (scratchable != null && !_activeSurfaces.Contains(scratchable))
                        {
                            _activeSurfaces.Add(scratchable);
                        }
                     }
                 }

                 if (_activeSurfaces.Count == 0) return;
            }

            Vector3 currentPos = transform.position;
            
            if (_hasLastPosition)
            {
                float distSqr = (currentPos - _lastPosition).sqrMagnitude;
                
                if (distSqr < 0.00001f) return;

                float worldRadius = CalculateWorldRadius();
                ApplyScratchSegmentToAll(_lastPosition, currentPos, worldRadius);
            }
            else
            {
                float worldRadius = CalculateWorldRadius();
                ApplyScratchSegmentToAll(currentPos, currentPos, worldRadius);
            }
            
            _lastPosition = currentPos;
            _hasLastPosition = true;
        }

        private void ApplyScratchSegmentToAll(Vector3 startPos, Vector3 endPos, float radius)
        {
            for (int i = _activeSurfaces.Count - 1; i >= 0; i--)
            {
                var surface = _activeSurfaces[i];
                if (surface == null || surface.Equals(null)) 
                {
                    _activeSurfaces.RemoveAt(i);
                    continue;
                }
                
                surface.ApplyScratchSegment(startPos, endPos, radius);
            }
        }

        private float CalculateWorldRadius()
        {
            float radius = 0f;
            if (_myCollider != null)
            {
                if (_myCollider is CircleCollider2D circle)
                {
                    float scale = Mathf.Max(transform.lossyScale.x, transform.lossyScale.y);
                    radius = circle.radius * scale;
                }
                else
                {
                    float extX = _myCollider.bounds.extents.x;
                    float extY = _myCollider.bounds.extents.y;
                    radius = Mathf.Min(extX > 0 ? extX : 100f, extY > 0 ? extY : 100f);
                    if (radius == 100f || radius <= 0.001f) radius = 0f;
                }
            }

            if (radius <= 0.001f)
            {
                 radius = _defaultFallbackRadius * Mathf.Max(transform.lossyScale.x, transform.lossyScale.y);
            }

            return radius;
        }
    }
}
