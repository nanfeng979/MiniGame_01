using GameHall;
using UnityEngine;
using YUEngine.Runtime;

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


        gameStateManager = new GameStateManager();

        YUObjectPool.SetHelper(new DefaultObjectPoolHelperGeneric());
        YUAssetsHandle.SetLoader(new AddressableAssetLoader());
        YUEvent.SetHelper(new DefaultEventHelper());
    }

    void Start()
    {
    }
}
