using System;
using UnityEngine;

namespace BlinkBlade.Camera
{
    [Serializable]
    public class ParallaxLayer : MonoBehaviour
    {
        public Transform LayerTransform;
        [Range(-0.5f, 1f)] public float ParallaxEffectY = 0.5f;

        [HideInInspector] public float TextureUnitSizeY;
    }
}