using RhythmDemo.Model;
using RhythmDemo.View;

namespace RhythmDemo.Presenter
{
    public class ScorePresenter
    {
        private readonly RhythmGameModel _model;
        private readonly IRhythmGameView _view;
        private int _lastReportedScore = int.MinValue;

        public ScorePresenter(RhythmGameModel model, IRhythmGameView view)
        {
            _model = model;
            _view = view;
        }

        public void Refresh()
        {
            if (_view == null)
            {
                return;
            }

            if (_model.Score == _lastReportedScore)
            {
                return;
            }

            _lastReportedScore = _model.Score;
            _view.UpdateScore(_lastReportedScore);
        }

        public void Reset()
        {
            _lastReportedScore = int.MinValue;
            Refresh();
        }
    }
}
