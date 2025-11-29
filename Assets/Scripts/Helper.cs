using System.Threading.Tasks;
using UnityEngine;
using YUEngine.Runtime;

public static class Helper
{
    /// <summary>
    /// 从 YUAssetsHandle 异步加载 Texture2D
    /// </summary>
    /// <param name="imagePath">图片资源路径</param>
    /// <returns>加载成功的 Texture2D，若失败则返回 null</returns>
    public static async Task<Texture2D> LoadTexture2DFromAddressablesAsync(string imagePath)
    {
        var tcs = new TaskCompletionSource<Texture2D>();

        YUAssetsHandle.LoadAsync<Texture2D>(imagePath, texture =>
        {
            // 注意：如果 texture 为 null（加载失败），也应 SetResult(null)
            tcs.SetResult(texture);
        });

        return await tcs.Task;
    }
}