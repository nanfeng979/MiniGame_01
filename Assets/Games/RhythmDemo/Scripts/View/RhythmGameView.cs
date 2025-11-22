using System;
using UnityEngine;
using UnityEngine.UI;
using YUEngine.Runtime;

namespace RhythmDemo.View
{
    [DisallowMultipleComponent]
    public class RhythmGameView : MonoBehaviour, IRhythmGameView
    {
        [Header("Canvas References")]
        [SerializeField]
        private Canvas rootCanvas;

        [SerializeField]
        private RectTransform gameplayArea;

        [Header("Tracks")]
        [SerializeField]
        private RectTransform[] trackZones = Array.Empty<RectTransform>();

        [SerializeField]
        private RectTransform[] trackSpawnAnchors = Array.Empty<RectTransform>();

        [Header("Judgement")]
        [SerializeField]
        private RectTransform judgementZone;

        [Header("UI")] 
        [SerializeField]
        private Text scoreLabel;

        [SerializeField]
        private Button stateControlButton;

        [SerializeField]
        private Text stateButtonText;

        [Header("Prefabs")]
        [SerializeField]
        private RhythmBlockView blockPrefab;

        private readonly Vector3[] _worldCornersCache = new Vector3[4];

        private const string BlockPoolKey = "RhythmBlockView";

        public int TrackCount => Mathf.Min(trackZones?.Length ?? 0, trackSpawnAnchors?.Length ?? 0);

        public void Init()
        {
            if (rootCanvas == null)
            {
                rootCanvas = GetComponentInParent<Canvas>();
            }

            // 注册 RhythmBlockView 对象池。
            if (blockPrefab != null)
            {
                YUObjectPool.RegisterPool<RhythmBlockView>(
                    BlockPoolKey,
                    createFunc: () =>
                    {
                        var block = Instantiate(blockPrefab, gameplayArea);
                        block.gameObject.SetActive(false);
                        return block;
                    },
                    actionOnGet: block =>
                    {
                        if (block != null)
                        {
                            block.gameObject.SetActive(true);
                        }
                    },
                    actionOnRelease: block =>
                    {
                        if (block != null)
                        {
                            block.gameObject.SetActive(false);
                        }
                    },
                    maxSize: 50
                );
            }
        }

        public Vector2 GetSpawnPosition(int trackIndex)
        {
            if (!IsValidTrackIndex(trackIndex) || gameplayArea == null)
            {
                return Vector2.zero;
            }

            return trackSpawnAnchors[trackIndex].anchoredPosition;
        }

        public RhythmBlockView CreateBlock(int trackIndex, Vector2 blockSize)
        {
            if (blockPrefab == null || gameplayArea == null || !IsValidTrackIndex(trackIndex))
            {
                return null;
            }

            var block = YUObjectPool.Get<RhythmBlockView>(BlockPoolKey);
            if (block == null)
            {
                return null;
            }

            // 重新配置块数据与位置。
            block.Configure(trackIndex, blockSize);
            block.SetAnchoredPosition(GetSpawnPosition(trackIndex));
            return block;
        }

        public void DestroyBlock(RhythmBlockView blockView)
        {
            if (blockView == null)
            {
                return;
            }

            YUObjectPool.Release(BlockPoolKey, blockView);
        }

        public bool IsBlockWithinJudgementZone(RhythmBlockView blockView, float tolerance)
        {
            if (blockView == null || judgementZone == null)
            {
                return false;
            }

            var blockRect = GetWorldRect(blockView.RectTransform);
            var zoneRect = GetWorldRect(judgementZone);
            zoneRect.yMin -= tolerance;
            zoneRect.yMax += tolerance;
            return zoneRect.Overlaps(blockRect, true);
        }

        public bool IsBlockOutOfBounds(RhythmBlockView blockView, float buffer)
        {
            if (blockView == null || gameplayArea == null)
            {
                return true;
            }

            var blockRect = GetWorldRect(blockView.RectTransform);
            var areaRect = GetWorldRect(gameplayArea);
            return blockRect.yMax < areaRect.yMin - buffer;
        }

        public bool TryGetTrackFromScreenPoint(Vector2 screenPosition, out int trackIndex)
        {
            if (trackZones == null)
            {
                trackIndex = -1;
                return false;
            }

            for (var i = 0; i < trackZones.Length; i++)
            {
                var zone = trackZones[i];
                if (zone == null)
                {
                    continue;
                }

                if (RectTransformUtility.RectangleContainsScreenPoint(zone, screenPosition, rootCanvas != null ? rootCanvas.worldCamera : null))
                {
                    trackIndex = i;
                    return true;
                }
            }

            trackIndex = -1;
            return false;
        }

        public float CalculateBlockOverlap(RhythmBlockView blockView, float tolerance)
        {
            if (blockView == null || judgementZone == null)
            {
                return 0f;
            }

            var blockRect = GetWorldRect(blockView.RectTransform);
            var zoneRect = GetWorldRect(judgementZone);
            
            // 扩展判定区域
            zoneRect.yMin -= tolerance;
            zoneRect.yMax += tolerance;

            // 计算重叠区域
            float overlapYMin = Mathf.Max(blockRect.yMin, zoneRect.yMin);
            float overlapYMax = Mathf.Min(blockRect.yMax, zoneRect.yMax);

            if (overlapYMax <= overlapYMin)
            {
                return 0f; // 无重叠
            }

            float overlapHeight = overlapYMax - overlapYMin;
            float blockHeight = blockRect.height;

            return blockHeight > 0f ? Mathf.Clamp01(overlapHeight / blockHeight) : 0f;
        }

        public void UpdateScore(int score)
        {
            if (scoreLabel != null)
            {
                scoreLabel.text = score.ToString();
            }
        }

        public void SetStateButtonText(string text)
        {
            if (stateButtonText != null)
            {
                stateButtonText.text = text;
            }
        }

        public void SetStateButtonCallback(Action onButtonPressed)
        {
            if (stateControlButton != null)
            {
                stateControlButton.onClick.RemoveAllListeners();
                if (onButtonPressed != null)
                {
                    stateControlButton.onClick.AddListener(() => onButtonPressed());
                }
            }
        }
        

        private Rect GetWorldRect(RectTransform rectTransform)
        {
            if (rectTransform == null)
            {
                return Rect.zero;
            }

            rectTransform.GetWorldCorners(_worldCornersCache);
            var size = _worldCornersCache[2] - _worldCornersCache[0];
            return new Rect(_worldCornersCache[0], size);
        }

        private bool IsValidTrackIndex(int trackIndex)
        {
            return trackIndex >= 0 && trackIndex < TrackCount;
        }
    }
}
