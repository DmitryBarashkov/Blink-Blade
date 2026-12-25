using BlinkBlade.Game;
using BlinkBlade.Players;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace BlinkBlade.UI
{
    public class ChooseShopItem : UIButton
    {
        [Inject] private readonly PlayerStats _playerStats;

        [SerializeField] private Toggle _toggle;
        [SerializeField] private ShopItem _item;

        public override void HandleClick()
        {
            _audioService.PlaySound(SoundType.ButtonClick);

            if (_toggle.IsActive() && _toggle.isOn == false)
            {
                _toggle.isOn = true;

                if (_item is WeaponItem)
                    _playerStats.CurrentWeaponId.Value = _item.Id;

                if (_item is SkinItem)
                    _playerStats.CurrentSkinId.Value = _item.Id;
            }
        }
    }
}