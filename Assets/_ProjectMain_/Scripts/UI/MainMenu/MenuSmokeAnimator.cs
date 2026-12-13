using TheSoulCollector.Core;
using UnityEngine;
using UnityEngine.UI;

namespace TheSoulCollector.UI
{
    public class MenuSmokeAnimator : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private TextAsset animationData;
        [SerializeField] private Image[] layers;

        private SmokeAnimationData _data;
        private RectTransform[] _rects;
        private float _time;

        private void Awake()
        {
            _data = JsonUtility.FromJson<SmokeAnimationData>(animationData.text);
            _rects = new RectTransform[layers.Length];
            for (int i = 0; i < layers.Length; i++)
            {
                _rects[i] = layers[i].rectTransform;
            }

            if (_data.Layers.Length != layers.Length)
            {
                GameLogger.Error($"{name}: animation has {_data.Layers.Length} layers but {layers.Length} images are assigned.", this);
                enabled = false;
            }
        }

        private void Update()
        {
            _time += Time.unscaledDeltaTime;
            int keyCount = _data.Layers[0].Keys.Length;
            float cycle = _data.SegmentDuration * keyCount;
            float position = Mathf.Repeat(_time, cycle) / _data.SegmentDuration;
            int from = Mathf.FloorToInt(position) % keyCount;
            int to = (from + 1) % keyCount;
            float blend = position - Mathf.Floor(position);

            for (int i = 0; i < layers.Length; i++)
            {
                SmokeLayerData layer = _data.Layers[i];
                ApplyKey(i, layer, layer.Keys[from], layer.Keys[to], blend);
            }
        }

        private void ApplyKey(int index, SmokeLayerData layer, SmokeKeyframe from, SmokeKeyframe to, float blend)
        {
            RectTransform rect = _rects[index];
            rect.anchoredPosition = new Vector2(Mathf.Lerp(from.X, to.X, blend), -Mathf.Lerp(from.Y, to.Y, blend));
            rect.localRotation = Quaternion.Euler(0f, 0f, -Mathf.LerpAngle(from.Angle, to.Angle, blend));
            float scaleX = Mathf.Lerp(from.Width, to.Width, blend) / layer.BaseWidth;
            float scaleY = Mathf.Lerp(from.Height, to.Height, blend) / layer.BaseHeight;
            rect.localScale = new Vector3(scaleX, scaleY, 1f);
            Color color = layers[index].color;
            color.a = Mathf.Lerp(from.Alpha, to.Alpha, blend);
            layers[index].color = color;
        }
    }
}
