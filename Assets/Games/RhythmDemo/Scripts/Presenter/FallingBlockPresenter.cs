using RhythmDemo.Model;
using RhythmDemo.View;
using UnityEngine;

namespace RhythmDemo.Presenter
{
    public class FallingBlockPresenter
    {
        public FallingBlockPresenter(FallingBlockModel model, RhythmBlockView view)
        {
            Model = model;
            View = view;
        }

        public FallingBlockModel Model { get; }

        public RhythmBlockView View { get; }

        public bool IsActive => !Model.IsConsumed && View != null;

        public void Tick(float deltaTime, bool isPaused = false)
        {
            if (!IsActive)
            {
                return;
            }

            Model.Advance(deltaTime, isPaused);
            View.SetAnchoredPosition(Model.Position);
        }

        public void SyncModelFromView()
        {
            if (View == null)
            {
                return;
            }

            Model.UpdatePosition(View.GetAnchoredPosition());
        }

        public void MarkConsumed()
        {
            Model.MarkConsumed();
        }
    }
}
