using System.Text.RegularExpressions;
using BlinkBlade.Game;
using TMPro;
using UnityEngine;
using YG;
using Zenject;

namespace BlinkBlade.UI
{
    public class ChooseLevelButton : UIButton
    {
        [Inject] private readonly LevelLoadService _service;

        [SerializeField] private TextMeshProUGUI _input;
        [SerializeField] private RectTransform _screen;

        public override void HandleClick()
        {
            _screen.gameObject.SetActive(false);

            string cleanText = Regex.Replace(_input.text.Trim(), @"[^\d]", string.Empty);

            if (int.TryParse(cleanText, out int levelNumber))
            {
                YG2.saves.Level = levelNumber;
                _service.LoadLevel(levelNumber).Forget();
            }
        }
    }
}