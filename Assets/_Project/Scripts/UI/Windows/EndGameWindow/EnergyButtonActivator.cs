using BlinkBlade.Game;
using UnityEngine;
using Zenject;

namespace BlinkBlade.UI
{
    public class EnergyButtonActivator : MonoBehaviour
    {
        [Inject] private readonly LevelState _levelState;

        [SerializeField] private RectTransform _energyPanel;

        private void OnEnable()
        {
            if (_levelState.IsOutOfEnergy.Value && _levelState.EnergyUsed.Value == false)
                _energyPanel.gameObject.SetActive(true);
            else
                _energyPanel.gameObject.SetActive(false);
        }
    }
}