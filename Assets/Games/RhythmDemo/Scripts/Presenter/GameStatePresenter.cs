using RhythmDemo.Model;
using RhythmDemo.View;

namespace RhythmDemo.Presenter
{
    public class GameStatePresenter
    {
        private readonly GameStateManager _stateManager;
        private readonly IRhythmGameView _view;

        private const string StartText = "开始";
        private const string PauseText = "暂停";
        private const string ResumeText = "继续";

        public GameStatePresenter(GameStateManager stateManager, IRhythmGameView view)
        {
            _stateManager = stateManager;
            _view = view;
            _stateManager.StateChanged += OnStateChanged;
            _view.SetStateButtonCallback(OnButtonPressed);
            UpdateButtonText();
        }

        public void Dispose()
        {
            _stateManager.StateChanged -= OnStateChanged;
            _view.SetStateButtonCallback(null);
        }

        private void OnButtonPressed()
        {
            _stateManager.TogglePlayPause();
        }

        private void OnStateChanged(GameState newState)
        {
            UpdateButtonText();
        }

        private void UpdateButtonText()
        {
            string buttonText = _stateManager.CurrentState switch
            {
                GameState.Stopped => StartText,
                GameState.Running => PauseText,
                GameState.Paused => ResumeText,
                _ => StartText
            };

            _view.SetStateButtonText(buttonText);
        }
    }
}