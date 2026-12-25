using BlinkBlade.Game;
using BlinkBlade.Players;

using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using YG;
using Zenject;

namespace BlinkBlade.UI
{
    public class EnergyBar : MonoBehaviour
    {
        [Inject] private readonly PlayerStats _playerStats;
        [Inject] private readonly Level _level;

        [SerializeField] private TextMeshProUGUI _valueText;
        [SerializeField] private Image _image;

        private float _minFillAmount = 0.25f;
        private float _maxFillAmount = 1;

        private float _maxEnergy;

        private void Awake()
        {
            SetMaxEnergy();

            _playerStats.CurrentEnergy.Subscribe((currentEnergy) =>
            {
                _valueText.text = currentEnergy.ToString();

                if (currentEnergy == 0)
                {
                    _image.gameObject.SetActive(false);
                }
                else
                {
                    _image.fillAmount = Mathf.Clamp(currentEnergy / _maxEnergy, _minFillAmount, _maxFillAmount);
                    _image.gameObject.SetActive(true);
                }
            })
            .AddTo(this);
        }

        private void OnEnable()
        {
            _level.LevelStarted += SetMaxEnergy;
        }

        private void OnDisable()
        {
            _level.LevelStarted -= SetMaxEnergy;
        }

        private void SetMaxEnergy()
        {
            _maxEnergy = YG2.saves.Energy;
        }
    }
}