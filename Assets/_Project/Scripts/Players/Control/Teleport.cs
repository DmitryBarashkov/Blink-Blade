using BlinkBlade.Camera;
using BlinkBlade.Game;
using UnityEngine;
using Zenject;

namespace BlinkBlade.Players
{
    public class Teleport
    {
        private const float HorizontalOffset = 0.8f;
        private const float VerticalOffset = 1.4f;

        private Weapon _weapon;
        private Transform _playerTransform;
        private CapsuleCollider _safePositionCollider;
        private Rigidbody _playerRigidbody;
        private ParticleSystem _effect;
        private CameraBoundsInstaller _cameraBoundsInstaller;
        private IAudioService _audioService;
        private LevelState _levelState;
        private float _playerHeight;
        private LayerMask _obstacleMask = LayerMask.GetMask("Ground");

        [Inject]
        public void Construct(IAudioService audioService, LevelState levelState, CameraBoundsInstaller cameraBoundsInstaller)
        {
            _audioService = audioService;
            _levelState = levelState;
            _cameraBoundsInstaller = cameraBoundsInstaller;
        }

        public void Initialize(
            Weapon weapon,
            Transform playerTransform,
            CapsuleCollider collider,
            Rigidbody rigidbody,
            ParticleSystem teleportEffect)
        {
            _weapon = weapon;
            _playerTransform = playerTransform;
            _safePositionCollider = collider;
            _playerRigidbody = rigidbody;
            _effect = teleportEffect;

            _playerHeight = _safePositionCollider.height * _playerTransform.lossyScale.y;
        }

        public void Perform()
        {
            if (_levelState.IsFirstTeleport.Value == false)
                _levelState.IsFirstTeleport.Value = true;

            _playerRigidbody.velocity = Vector3.zero;
            _playerRigidbody.angularVelocity = Vector3.zero;
            _playerTransform.position = GetSafePosition();

            _cameraBoundsInstaller.SetAim(_playerTransform);
            _weapon.ReturnToWeaponHandler();

            _effect.Play();
            _audioService.PlaySound(SoundType.Teleport);
        }

        public void ChangeWeapon(Weapon weapon)
        {
            _weapon = weapon;
        }

        private Vector3 GetSafePosition()
        {
            Vector3 finalPosition = _weapon.transform.position;
            float halfHeight = _playerHeight / 2f;

            finalPosition = GetCorrectedHorizontalPosition(finalPosition, Vector3.right);
            finalPosition = GetCorrectedHorizontalPosition(finalPosition, Vector3.left);
            finalPosition = GetCorrectedCeilingPosition(halfHeight, finalPosition);
            finalPosition = GetCorrectedFloorPosition(halfHeight, finalPosition);

            return finalPosition;
        }

        private Vector3 GetCorrectedHorizontalPosition(Vector3 targetPosition, Vector3 direction)
        {
            if (Physics.Raycast(targetPosition, direction, out RaycastHit hit, HorizontalOffset, _obstacleMask))
                targetPosition.x = hit.point.x - (direction.x * HorizontalOffset);

            return targetPosition;
        }

        private Vector3 GetCorrectedCeilingPosition(float halfHeight, Vector3 position)
        {
            float checkDistance = halfHeight + VerticalOffset;

            if (Physics.Raycast(position, Vector3.up, out RaycastHit hit, checkDistance, _obstacleMask))
            {
                float overlap = checkDistance - hit.distance;

                if (overlap > 0)
                    position.y -= overlap;
            }

            return position;
        }

        private Vector3 GetCorrectedFloorPosition(float halfHeight, Vector3 position)
        {
            float checkDist = halfHeight + HorizontalOffset;

            if (Physics.Raycast(position, Vector3.down, out RaycastHit hit, checkDist, _obstacleMask))
                position.y = hit.point.y;

            return position;
        }
    }
}