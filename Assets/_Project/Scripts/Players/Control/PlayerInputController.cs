using System;
using BlinkBlade.Game;
using UnityEngine;
using Zenject;

namespace BlinkBlade.Players
{
    public sealed class PlayerInputController : ITickable
    {
        private const float HoldThreshold = 0.18f;

        private LevelState _levelState;
        private PlayerStats _playerStats;
        private Teleport _teleport;
        private Aimer _aimer;
        private bool _canTeleport;
        private bool _buttonPressed;

        private float _pressTimer;

        public event Action OutOfEnergy;

        public event Action<PlayerState> ChangePlayerState;

        public void Initialize(
            LevelState levelState,
            PlayerStats playerStats,
            Teleport teleport,
            Aimer aimer)
        {
            _levelState = levelState;
            _playerStats = playerStats;
            _teleport = teleport;
            _aimer = aimer;
        }

        public void Tick()
        {
            if (_buttonPressed == false)
                return;

            _pressTimer += Time.deltaTime;
        }

        public void HandleAttackInputDown(PlayerState state)
        {
            _buttonPressed = true;
            _pressTimer = 0f;

            if (_canTeleport)
            {
                _playerStats.CurrentEnergy.Value--;
                _canTeleport = false;
                _teleport.Perform();
                _levelState.IsWeaponThrown.Value = false;

                if (_playerStats.CurrentEnergy.Value == 0)
                {
                    StopAim(true);
                    OutOfEnergy?.Invoke();
                }
                else
                {
                    StartAim();
                }

                return;
            }

            switch (state)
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

        public void HandleAttackInputUp(PlayerState state)
        {
            if (_canTeleport)
                return;

            if (state == PlayerState.IsAiming && _buttonPressed == true && _pressTimer >= HoldThreshold)
            {
                _buttonPressed = false;
                StopAim();
            }
        }

        public void Reset()
        {
            _buttonPressed = false;
            _pressTimer = 0f;
            _canTeleport = false;
        }

        private void StartAim()
        {
            _aimer.StartAim();
            _canTeleport = false;

            ChangePlayerState?.Invoke(PlayerState.IsAiming);
        }

        private void StopAim(bool isDefeated = false)
        {
            if (isDefeated)
            {
                _aimer.StopAim(false);
                _canTeleport = false;
            }
            else
            {
                _aimer.StopAim(isDefeated == false);
                _canTeleport = true;

                ChangePlayerState?.Invoke(PlayerState.Idle);
            }
        }
    }
}