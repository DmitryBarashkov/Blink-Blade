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

        private void LateUpdate()
        {
            if (_cameraTransform == null)
            {
                if (UnityEngine.Camera.main == null)
                    return;

                _cameraTransform = UnityEngine.Camera.main.transform;
            }

            float cameraY = _cameraTransform.position.y;
            float deltaY = cameraY - _lastCameraY;
            _lastCameraY = cameraY;

            for (int i = 0; i < layers.Count; i++)
            {
                ParallaxLayer layer = layers[i];

                if (layer.LayerTransform == null)
                    continue;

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