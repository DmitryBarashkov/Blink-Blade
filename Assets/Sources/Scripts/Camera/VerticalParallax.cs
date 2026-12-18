using System.Collections.Generic;
using Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BlinkBlade.Camera
{
    public class VerticalParallax : MonoBehaviour
    {
        [SerializeField] private List<ParallaxLayer> layers = new List<ParallaxLayer>();

        private float _lastCameraY;
        private Transform _cameraTransform;
        private bool _isInitialized;

        private void Awake()
        {
            foreach (var layer in layers)
            {
                if (layer.LayerTransform == null)
                    continue;

                SpriteRenderer spriteRenderer = layer.LayerTransform.GetComponent<SpriteRenderer>();

                if (spriteRenderer != null)
                    layer.TextureUnitSizeY = spriteRenderer.bounds.size.y;
            }
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            CinemachineCore.CameraUpdatedEvent.AddListener(OnCameraUpdated);
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            CinemachineCore.CameraUpdatedEvent.RemoveListener(OnCameraUpdated);
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            _isInitialized = false;
            _cameraTransform = null;
        }

        private void OnCameraUpdated(CinemachineBrain brain)
        {
            if (_cameraTransform == null)
            {
                if (brain == null) return;
                _cameraTransform = brain.transform;
            }

            if (!_isInitialized)
            {
                _lastCameraY = _cameraTransform.position.y;
                _isInitialized = true;
                return;
            }

            float cameraY = _cameraTransform.position.y;
            float deltaY = cameraY - _lastCameraY;
            _lastCameraY = cameraY;

            for (int i = 0; i < layers.Count; i++)
            {
                ParallaxLayer layer = layers[i];
                if (layer.LayerTransform == null) continue;

                Vector3 pos = layer.LayerTransform.position;
                pos.y += deltaY * layer.ParallaxEffectY;

                if (layer.TextureUnitSizeY > 0f)
                {
                    float distanceY = cameraY - pos.y;

                    while (Mathf.Abs(distanceY) >= layer.TextureUnitSizeY)
                    {
                        float direction = Mathf.Sign(distanceY);
                        pos.y += layer.TextureUnitSizeY * direction;
                        distanceY = cameraY - pos.y;
                    }
                }

                layer.LayerTransform.position = pos;
            }
        }
    }
}