using DG.Tweening;
using UnityEngine;

namespace SkinCare {
    [RequireComponent(typeof(SpriteRenderer))]
    public class SoiObj : MonoBehaviour {
        [SerializeField] private float moveDownDistance = 2f;
        [SerializeField] private float duration = 0.5f;

        private SpriteRenderer _spriteRenderer;

        public bool IsRemoved { get; private set; }

        private void Awake() {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void Remove() {
            if (IsRemoved)
                return;

            IsRemoved = true;

            Sequence sequence = DOTween.Sequence();

            sequence.Join(
                transform.DOMoveY(
                    transform.position.y - moveDownDistance,
                    duration)
                .SetEase(Ease.InQuad));

            sequence.Join(
                _spriteRenderer.DOFade(
                    0f,
                    duration));

            sequence.OnComplete(() => {
                gameObject.SetActive(false);
            });
        }
    }
}