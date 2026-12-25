using BlinkBlade.Players;
using UnityEngine;
using YG;
using Zenject;

namespace BlinkBlade.UI
{
    public class DebugCoinsButton : UIButton
    {
        [Inject] private readonly PlayerStats _playerStats;

        [SerializeField] private RectTransform _screen;

        private int _coinsBoost = 5000;

        public override void HandleClick()
        {
            YG2.saves.Coins += _coinsBoost;
            _playerStats.CurrentCoins.Value = YG2.saves.Coins;

            _screen.gameObject.SetActive(false);
        }
    }
}
