using BlinkBlade.Players;
using UnityEngine;
using YG;
using Zenject;

namespace BlinkBlade.UI
{
    public class DebugEnergyButton : UIButton
    {
        [Inject] private readonly PlayerStats _playerStats;

        [SerializeField] private RectTransform _screen;

        private int _energyBoost = 50;

        public override void HandleClick()
        {
            YG2.saves.Energy += _energyBoost;
            _playerStats.CurrentEnergy.Value = YG2.saves.Energy;

            _screen.gameObject.SetActive(false);
        }
    }
}