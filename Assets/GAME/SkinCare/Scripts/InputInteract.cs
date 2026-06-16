using DG.Tweening;
using GVS.Core.Observer;
using System;
using UnityEngine;

namespace SkinCare {
    public class InputInteract : MonoBehaviour {
        [SerializeField] private float dragZRotation = 30f;
        [SerializeField] private float returnDuration = 0.3f;

        private Camera _camera;

        private bool _isDragging;

        private Vector3 _offset;

        private Vector3 _startPosition;

        private Quaternion _startRotation;

        private Tween _moveTween;

        private Tween _rotateTween;

        public Action OnOutInput;

        private void Start() {
            _camera = Camera.main;
        }

        private void Update() {
            if (Input.GetMouseButtonDown(0)) {
                StartDrag();
            }

            if (_isDragging) {
                Drag();
            }

            if (Input.GetMouseButtonUp(0)) {
                EndDrag();
            }
        }

        private void StartDrag() {
            _moveTween?.Kill();
            _rotateTween?.Kill();

            _startPosition = transform.position;

            _startRotation = transform.rotation;

            Vector3 mouseWorldPos = GetMouseWorldPosition();

            _offset = transform.position - mouseWorldPos;

            _isDragging = true;

            transform.DORotate(
                new Vector3(0f, 0f, dragZRotation),
                0.15f
            );
        }

        private void Drag() {
            Vector3 mouseWorldPos = GetMouseWorldPosition();

            transform.position =
                mouseWorldPos + _offset;
        }

        private void EndDrag() {
            _isDragging = false;

            _moveTween = transform.DOMove(
                _startPosition,
                returnDuration
            ).SetEase(Ease.OutBack).OnComplete(() => {
                OnOutInput?.Invoke();
            });

            _rotateTween = transform.DORotateQuaternion(
                _startRotation,
                returnDuration
            ).SetEase(Ease.OutBack);
        }

        private Vector3 GetMouseWorldPosition() {
            Vector3 mousePos =
                Input.mousePosition;

            mousePos.z =
                Mathf.Abs(
                    _camera.transform.position.z -
                    transform.position.z
                );

            Vector3 worldPos =
                _camera.ScreenToWorldPoint(mousePos);

            worldPos.z =
                transform.position.z;

            return worldPos;
        }
    }
}