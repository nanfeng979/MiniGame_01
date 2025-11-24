using GameHall;
using UnityEngine;

public partial class App : MonoBehaviour
{
    public static App Instance { get; private set; }

    private GameStateManager gameStateManager;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        gameStateManager = new GameStateManager();
    }
}
