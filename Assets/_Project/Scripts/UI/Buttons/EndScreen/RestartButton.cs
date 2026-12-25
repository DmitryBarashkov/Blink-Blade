using BlinkBlade.Game;

using Zenject;

namespace BlinkBlade.UI
{
    public class RestartButton : EndScreenButton
    {
        [Inject] private readonly Level _level;
        [Inject] private readonly LevelState _levelState;

        public override void HandleClick()
        {
            _audioService.PlaySound(SoundType.ButtonClick);

            _level.Restart();
            _screen.Close();
            _levelState.EnergyUsed.Value = false;
        }
    }
}