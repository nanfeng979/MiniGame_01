using UnityEngine;
using UnityEngine.UI;

namespace RhythmDemo.View
{
    [RequireComponent(typeof(RectTransform))]
    [DisallowMultipleComponent]
    public class RhythmBlockView : MonoBehaviour
    {
        private Image blockImage;

        private RectTransform _rectTransform;

        public int TrackIndex { get; private set; }

        public RectTransform RectTransform => _rectTransform ??= GetComponent<RectTransform>();

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            EnsureImageReference();
        }

        public void Configure(int trackIndex, Vector2 size)
        {
            TrackIndex = trackIndex;
            RectTransform.sizeDelta = size;
        }

        public void SetAnchoredPosition(Vector2 anchoredPosition)
        {
            RectTransform.anchoredPosition = anchoredPosition;
        }

        public Vector2 GetAnchoredPosition()
        {
            return RectTransform.anchoredPosition;
        }

        private void EnsureImageReference()
        {
            if (blockImage != null)
            {
                return;
            }

            blockImage = GetComponent<Image>();
            if (blockImage == null)
            {
                blockImage = gameObject.AddComponent<Image>();
                blockImage.color = Color.white;
            }
        }
    }
}
