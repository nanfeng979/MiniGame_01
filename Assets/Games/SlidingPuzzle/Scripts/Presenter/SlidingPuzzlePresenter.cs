using System;
using UnityEngine;
using SlidingPuzzle.Model;
using SlidingPuzzle.View;
using GameHall;

namespace SlidingPuzzle.Presenter
{
    /// <summary>
    /// 滑动拼图游戏主Presenter - 协调各个子Presenter
    /// </summary>
    public class SlidingPuzzlePresenter : MonoBehaviour
    {
        private SlidingPuzzleModel _model;
        private ISlidingPuzzleView _view;
        
        // 子Presenter
        public TopButtonsPresenter topButtonsPresenter;
        
        public void InitUI(ISlidingPuzzleView view)
        {
            _view = view;
            _view.InitUI();
            
            // 初始化模型
            _model = new SlidingPuzzleModel();

            // 初始化子Presenter
            topButtonsPresenter.InitUI();
        }

        
        public void Tick(float deltaTime)
        {
            // 只在运行状态下更新游戏时间
            if (App.Instance.IsRunning)
            {
                _model.UpdatePlayTime(deltaTime);
                _view.UpdatePlayTime(_model.PlayTime);
            }
        }
        
        public void Reset()
        {
            _model.Reset();
            _view.ResetUI();
        }
        
        /// <summary>
        /// 开始游戏
        /// </summary>
        public void StartGame()
        {
            App.Instance.StartGame();
        }

        public void StopGame()
        {
            App.Instance.StopGame();
        }
    }
}