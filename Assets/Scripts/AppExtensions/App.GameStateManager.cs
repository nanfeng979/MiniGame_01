using GameHall;
using UnityEngine;

public partial class App : MonoBehaviour
{
    public void StartGame()
    {
        gameStateManager.StartGame();
    }

    public void PauseGame()
    {
        gameStateManager.PauseGame();
    }

    public void ResumeGame()
    {
        gameStateManager.ResumeGame();
    }

    public void StopGame()
    {
        gameStateManager.StopGame();
    }

    public bool IsRunning => gameStateManager.IsRunning;
}