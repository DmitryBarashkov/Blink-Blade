using BlinkBlade.Game;
using Zenject;

namespace BlinkBlade.UI
{
    public class StartButton : UIButton
    {
        [Inject] private readonly BetweenLevelScreen _screen;
        [Inject] private readonly Level _level;

        public override void HandleClick()
        {
            if (_screen != null)
                _screen.Deactivate();

            _level.StartPlay();
        }
    }
}