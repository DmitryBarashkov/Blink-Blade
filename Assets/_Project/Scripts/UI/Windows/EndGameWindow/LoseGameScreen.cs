using BlinkBlade.Game;
using TMPro;
using UnityEngine;
using Zenject;

namespace BlinkBlade.UI
{
    public class LoseGameScreen : MonoBehaviour
    {
        [Inject] private readonly Level _level;

        [SerializeField] private TextMeshProUGUI _levelNumber;

        private void OnEnable()
        {
            _levelNumber.text = _level.LevelNumber.ToString();
        }
    }
}