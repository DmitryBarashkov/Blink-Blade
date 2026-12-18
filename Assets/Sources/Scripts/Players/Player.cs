using System;

using BlinkBlade.Enemies;
using BlinkBlade.Game;

using UnityEditor;
using UnityEngine;
using YG;
using Zenject;

namespace BlinkBlade.Players
{
    [RequireComponent(typeof(Animator))]
    [RequireComponent(typeof(CapsuleCollider))]
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(HitEffectSpawner))]
    public class Player : MonoBehaviour
    {
        [SerializeField] private ParticleSystem _teleportEffect;
        [SerializeField] private WeaponHandler _weaponHandler;
        [SerializeField] private GroundChecker _groundChecker;

        [Inject] private PlayerStats _playerStats;
        [Inject] private Level _level;

        private Transform _transform;
        private Vector3 _initialPosition;
        private Quaternion _initialRotation;
        private GameObject _gameObject;

        private PlayerAnimator _animator;
        private Rigidbody _rigidBody;
        private CapsuleCollider _collider;
        private HitEffectSpawner _effect;
        private int _alivelayerMask;
        private int _invincibleMask;

        private InputService _input;
        private IAudioService _audioService;
        private LevelState _levelState;
        private Aimer _aimer;
        private Teleport _teleport;
        private PlayerWeaponController _weaponController;

        private PlayerState _state;

        private bool _canTeleport;
        private bool _isInvincible;

        public event Action Dead;

        private enum PlayerState
        {
            Idle,
            IsAiming,
            IsDead,
        }

        public bool IsInvincible => _isInvincible;

        [Inject]
        public void Construct(
            InputService input,
            PlayerWeaponController weaponController,
            Teleport teleport,
            Aimer aimer,
            IAudioService audioService,
            LevelState levelState)
        {
            _input = input;
            _weaponController = weaponController;
            _teleport = teleport;
            _aimer = aimer;

            _audioService = audioService;
            _levelState = levelState;

            _transform = transform;
            _initialPosition = _transform.position;
            _initialRotation = _transform.rotation;

            InitializeComponents();
        }

        private void OnEnable()
        {
            _input.AttackBtnPressed += OnAttackButtonPressed;
            _input.MenuOpenBtnPressed += OnMenuOpenBtnPressed;
            _groundChecker.Grounded += OnGroundedChange;
            _level.LevelFinished += OnLevelFinished;
        }

        private void OnDisable()
        {
            _input.AttackBtnPressed -= OnAttackButtonPressed;
            _input.MenuOpenBtnPressed -= OnMenuOpenBtnPressed;
            _groundChecker.Grounded -= OnGroundedChange;
            _level.LevelFinished -= OnLevelFinished;
        }

        private void Update()
        {
            if (_input != null)
                _input.GetInput();

            if (_state == PlayerState.IsAiming)
                _aimer.PerformAim();
        }

        public void Initialize(Vector3 position, Quaternion rotation)
        {
            _initialPosition = position;
            _initialRotation = rotation;

            _transform.position = _initialPosition;
            _transform.rotation = _initialRotation;

            _playerStats.CurrentEnergy.Value = YG2.saves.Energy;

            _state = PlayerState.Idle;
            _canTeleport = false;

            _gameObject.layer = _alivelayerMask;

            SetInvincibility(false);

            _aimer.Initialize(_transform, _animator);

            _rigidBody.isKinematic = false;
            _rigidBody.useGravity = false;

            _collider.enabled = true;
            _animator.SetDied(false);
            _groundChecker.gameObject.SetActive(true);

            _weaponController.ActivateWeapon();
        }

        public void Die(ContactPoint hitPoint)
        {
            Dead?.Invoke();

            _input.Deactivate();

#if UNITY_EDITOR
            if (EditorPrefs.GetBool("EnabledBlood"))
#else
    if (true) 
#endif
            {
                _effect.Perform(hitPoint);
            }

            _audioService.PlaySound(SoundType.Hurt);

            _weaponController.DeactivateWeapon();

            SetInvincibility(true);
            ResetVelocity();

            _rigidBody.useGravity = true;

            Defeat();
            StopAim(true);

            _state = PlayerState.IsDead;
            _canTeleport = false;
        }

        public void Activate()
        {
            _collider.enabled = true;

            SetInvincibility(false);
        }

        private void InitializeComponents()
        {
            _animator = new PlayerAnimator(GetComponent<Animator>());

            _rigidBody = GetComponent<Rigidbody>();
            _collider = GetComponent<CapsuleCollider>();
            _effect = GetComponent<HitEffectSpawner>();

            _weaponController.Initialize(_weaponHandler);
            _teleport.Initialize(_weaponController.CurrentWeapon, _transform, _collider, _rigidBody, _teleportEffect);

            _gameObject = gameObject;

            _alivelayerMask = LayerMask.NameToLayer("Player");
            _invincibleMask = LayerMask.NameToLayer("InvinciblePlayer");
        }

        private void SetInvincibility(bool value)
        {
            _isInvincible = value;
            _gameObject.layer = _isInvincible ? _invincibleMask : _alivelayerMask;
        }

        private void StartAim()
        {
            _aimer.StartAim();
            _canTeleport = false;
            _state = PlayerState.IsAiming;
        }

        private void StopAim(bool isDefeated = false)
        {
            _aimer.StopAim(isDefeated == false);
            _canTeleport = true;
            _state = PlayerState.Idle;
        }

        private void OnAttackButtonPressed()
        {
            if (_canTeleport)
            {
                _playerStats.CurrentEnergy.Value--;
                _canTeleport = false;
                _teleport.Perform();
                _levelState.IsWeaponThrown.Value = false;

                if (_playerStats.CurrentEnergy.Value == 0)
                    Defeat(true);
                else
                    StartAim();

                return;
            }

            switch (_state)
            {
                case PlayerState.Idle:
                    StartAim();
                    break;
                case PlayerState.IsAiming:
                    StopAim();
                    break;
                default:
                    break;
            }
        }

        private void OnMenuOpenBtnPressed()
        {
            if (_levelState.IsWeaponThrown.Value == false)
            {
                _state = PlayerState.Idle;
                _aimer.StopAim(false);
                _level.ShowMenu();
            }
        }

        private void Defeat(bool isOutOfEnergy = false)
        {
            StopAim(true);
            _level.Lose(isOutOfEnergy);
            _levelState.IsWeaponThrown.Value = false;

            if (isOutOfEnergy)
            {
                _collider.enabled = false;
                SetInvincibility(true);
            }
        }

        private void OnGroundedChange(bool value)
        {
            _animator.SetGrounded(value);

            if (_state == PlayerState.IsDead && value)
            {
                _groundChecker.gameObject.SetActive(false);
                _rigidBody.useGravity = false;
                _rigidBody.isKinematic = true;
                _collider.enabled = false;
                _animator.SetDied(true);
                _audioService.PlaySound(SoundType.FallingOnGround);
            }
        }

        private void ResetVelocity()
        {
            _rigidBody.velocity = Vector3.zero;
            _rigidBody.angularVelocity = Vector3.zero;
        }

        private void OnLevelFinished()
        {
            SetInvincibility(true);
            _levelState.IsWeaponThrown.Value = false;
        }

        public class Factory : PlaceholderFactory<UnityEngine.Object, Player>
        {
        }
    }
}