using System;
using SlidingPuzzle.View;
using UnityEngine;
using UnityEngine.UI;

public class TopButtonsView : MonoBehaviour, ITopButtonsView
{
    [SerializeField]
    private Button pauseButton;

    public event Action OnPauseButtonClicked;

    public void InitUI()
    {
        if (pauseButton != null)
        {
            pauseButton.onClick.AddListener(() =>
            {
                OnPauseButtonClicked?.Invoke();
            });
        }
    }
}