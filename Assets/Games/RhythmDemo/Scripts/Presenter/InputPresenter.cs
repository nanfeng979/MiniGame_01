using System;
using RhythmDemo.View;
using UnityEngine;

namespace RhythmDemo.Presenter
{
    public class InputPresenter
    {
        public event Action<int> TrackPressed;

        public void Tick(IRhythmGameView view)
        {
            if (view == null)
            {
                return;
            }

            HandleMouseInput(view);
            HandleTouchInput(view);
        }

        private void HandleMouseInput(IRhythmGameView view)
        {
            if (!Input.GetMouseButtonDown(0))
            {
                return;
            }

            if (view.TryGetTrackFromScreenPoint(Input.mousePosition, out var trackIndex))
            {
                TrackPressed?.Invoke(trackIndex);
            }
        }

        private void HandleTouchInput(IRhythmGameView view)
        {
            if (Input.touchCount <= 0)
            {
                return;
            }

            foreach (var touch in Input.touches)
            {
                if (touch.phase != TouchPhase.Began)
                {
                    continue;
                }

                if (view.TryGetTrackFromScreenPoint(touch.position, out var trackIndex))
                {
                    TrackPressed?.Invoke(trackIndex);
                }
            }
        }
    }
}
