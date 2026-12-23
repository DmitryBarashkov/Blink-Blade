using System;
using UnityEngine;

namespace BlinkBlade.Players
{
    public class AimingArrow : MonoBehaviour
    {
        [SerializeField] private float _offset = 50f;
        [SerializeField] private float _playerHeightOffset = 1.2f;

        private RectTransform _rectTransform;
        private Vector2 _direction;
        private float _maxWidth;
        private Transform _playerTransform;
        private bool _isActive;

        public Vector2 Direction => _direction;

        private void Update()
        {
            if (_isActive)
                SetPosition();
        }

        public void Initialize(Transform playerTransform)
        {
            _rectTransform = GetComponent<RectTransform>();
            _maxWidth = _rectTransform.sizeDelta.x;
            _playerTransform = playerTransform;
        }

        public void Show()
        {
            _isActive = true;
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            _rectTransform.sizeDelta = new Vector2(_maxWidth, _rectTransform.sizeDelta.y);

            _isActive = false;
            gameObject.SetActive(false);
        }

        private void SetPosition()
        {
            if (_playerTransform == null || _playerTransform.position == Vector3.zero)
                throw new ArgumentNullException(nameof(_playerTransform));

            Vector3 position = _playerTransform.position + (_playerHeightOffset * Vector3.up);
            Vector2 playerCanvasPosition = UnityEngine.Camera.main.WorldToScreenPoint(position);
            Vector2 targetPosition = Input.touchCount > 0 ? Input.GetTouch(0).position : Input.mousePosition;

            _direction = (targetPosition - playerCanvasPosition).normalized;

            float angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
            float scaledOffset = _offset * _rectTransform.lossyScale.x;

            _rectTransform.position = playerCanvasPosition + (_direction * scaledOffset);
            _rectTransform.rotation = Quaternion.Euler(0, 0, angle);

            float distance = (targetPosition - playerCanvasPosition).magnitude;

            if (distance > 0.01f)
            {
                float width = Mathf.Clamp(distance, 0, _maxWidth);

                _rectTransform.sizeDelta = new Vector2(width, _rectTransform.sizeDelta.y);
            }
        }
    }
}