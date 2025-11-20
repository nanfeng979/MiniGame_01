using RhythmDemo.Model;
using RhythmDemo.Presenter;
using RhythmDemo.View;
using UnityEngine;
using YUEngine.Runtime;

namespace RhythmDemo
{
    [DisallowMultipleComponent]
    public class RhythmGameEntry : MonoBehaviour
    {
        [SerializeField]
        private RhythmGameView view;

        [SerializeField]
        private RhythmGameConfig config = new RhythmGameConfig();

        private RhythmGamePresenter _presenter;

        private void Awake()
        {
            YUObjectPool.SetHelper(new DefaultObjectPoolHelperGeneric());

            if (view == null)
            {
                view = GetComponentInChildren<RhythmGameView>();
            }

            if (view == null)
            {
                Debug.LogError("RhythmGameEntry: RhythmGameView reference is missing. Setup halted.", this);
                enabled = false;
                return;
            }

            if (config == null)
            {
                config = new RhythmGameConfig();
            }

            _presenter = new RhythmGamePresenter(view, config);
            _presenter.Reset();
        }

        private void Update()
        {
            _presenter?.Tick(Time.deltaTime);
        }

        private void OnDestroy()
        {
            _presenter?.Dispose();
            _presenter = null;
        }
    }
}
