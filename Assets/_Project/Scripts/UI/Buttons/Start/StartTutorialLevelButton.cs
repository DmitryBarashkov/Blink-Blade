using BlinkBlade.Game;
using UnityEngine;
using Zenject;

namespace BlinkBlade.UI
{
    public class StartTutorialLevelButton : UIButton
    {
        [Inject] private readonly Level _level;

        [SerializeField] private UIScreen _tutorialScreen;

        public override void HandleClick()
        {
            if (_tutorialScreen != null)
                _tutorialScreen.gameObject.SetActive(false);

            _level.StartPlay();
        }
    }
}