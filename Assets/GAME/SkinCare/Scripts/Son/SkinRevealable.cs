using UnityEngine;
using Game.Systems.Interaction;
using System.Collections.Generic;

namespace SkinCare {
    [RequireComponent(typeof(SpriteRenderer))]
    public class SkinRevealable : MonoBehaviour, IScratchable {
        [Header("Settings")]
        [Range(0f, 1f)]
        [SerializeField] private float _softness = 0.5f;

        [SerializeField] private float _scratchScale = 1f;

        [Header("Performance")]
        [SerializeField] private int _maxTextureSize = 512;

        private SpriteRenderer _spriteRenderer;

        private Texture2D _revealTexture;

        private Color[] _originalPixels;

        private int _texWidth;
        private int _texHeight;

        private float _pixelsPerUnit;
        private Vector2 _pivotPixels;

        private bool _isInitialized;

        private float _lastProcessTime;

        private const float PROCESS_INTERVAL = 0.033f;

        private float _revealPercent;
        public float RevealPercent => _revealPercent;

        private struct ScratchSegment {
            public Vector3 start;
            public Vector3 end;
            public float radius;
        }

        private readonly Queue<ScratchSegment> _scratchQueue =
            new Queue<ScratchSegment>();

        public bool IsInitialized() => _isInitialized;

        private void Awake() {
            _spriteRenderer = GetComponent<SpriteRenderer>();

            if (_spriteRenderer.sprite == null) {
                enabled = false;
            }
        }

        private void Start() {
            InitTexture();
        }

        private void Update() {
            if (HasPendingScratches()) {
                ProcessBatchedScratches();
            }
        }

        public void InitTexture() {
            if (_isInitialized)
                return;

            _isInitialized = true;

            Sprite sourceSprite = _spriteRenderer.sprite;
            Rect sourceRect = sourceSprite.textureRect;

            int originalWidth = (int)sourceRect.width;
            int originalHeight = (int)sourceRect.height;

            bool needsDownsample =
                originalWidth > _maxTextureSize ||
                originalHeight > _maxTextureSize;

            if (needsDownsample) {
                float scale = Mathf.Min(
                    (float)_maxTextureSize / originalWidth,
                    (float)_maxTextureSize / originalHeight);

                _texWidth = Mathf.Max(1, Mathf.RoundToInt(originalWidth * scale));

                _texHeight = Mathf.Max(1, Mathf.RoundToInt(originalHeight * scale));
            }
            else {
                _texWidth = originalWidth;
                _texHeight = originalHeight;
            }

            _pixelsPerUnit = sourceSprite.pixelsPerUnit;
            _pivotPixels = sourceSprite.pivot;

            if (needsDownsample) {
                float scale = (float)_texWidth / originalWidth;

                _pivotPixels *= scale;
            }

            _revealTexture = new Texture2D(
                _texWidth,
                _texHeight,
                TextureFormat.RGBA32,
                false);

            _revealTexture.filterMode =
                sourceSprite.texture.filterMode;

            _revealTexture.wrapMode =
                TextureWrapMode.Clamp;

            try {
                Texture2D workingTexture =
                    sourceSprite.texture;

                bool destroyWorkingTex = false;

                if (!workingTexture.isReadable) {
                    RenderTexture rt =
                        RenderTexture.GetTemporary(
                            workingTexture.width,
                            workingTexture.height,
                            0);

                    Graphics.Blit(workingTexture, rt);

                    RenderTexture previous =
                        RenderTexture.active;

                    RenderTexture.active = rt;

                    Texture2D readable =
                        new Texture2D(
                            workingTexture.width,
                            workingTexture.height,
                            TextureFormat.RGBA32,
                            false);

                    readable.ReadPixels(
                        new Rect(
                            0,
                            0,
                            rt.width,
                            rt.height),
                        0,
                        0);

                    readable.Apply();

                    RenderTexture.active = previous;

                    RenderTexture.ReleaseTemporary(rt);

                    workingTexture = readable;
                    destroyWorkingTex = true;
                }

                Color[] sourcePixels;

                if (needsDownsample) {
                    Color[] originalPixels =
                        workingTexture.GetPixels(
                            (int)sourceRect.x,
                            (int)sourceRect.y,
                            (int)sourceRect.width,
                            (int)sourceRect.height);

                    sourcePixels =
                        new Color[_texWidth * _texHeight];

                    float xRatio =
                        sourceRect.width / _texWidth;

                    float yRatio =
                        sourceRect.height / _texHeight;

                    for (int y = 0; y < _texHeight; y++) {
                        int srcY =
                            Mathf.FloorToInt(y * yRatio);

                        for (int x = 0; x < _texWidth; x++) {
                            int srcX =
                                Mathf.FloorToInt(x * xRatio);

                            sourcePixels[
                                y * _texWidth + x] =
                                originalPixels[
                                    srcY * (int)sourceRect.width + srcX];
                        }
                    }
                }
                else {
                    sourcePixels =
                        workingTexture.GetPixels(
                            (int)sourceRect.x,
                            (int)sourceRect.y,
                            (int)sourceRect.width,
                            (int)sourceRect.height);
                }

                _originalPixels =
                    new Color[sourcePixels.Length];

                System.Array.Copy(
                    sourcePixels,
                    _originalPixels,
                    sourcePixels.Length);

                Color[] hiddenPixels =
                    new Color[sourcePixels.Length];

                for (int i = 0; i < hiddenPixels.Length; i++) {
                    hiddenPixels[i] = sourcePixels[i];
                    hiddenPixels[i].a = 0f;
                }

                _revealTexture.SetPixels(hiddenPixels);
                _revealTexture.Apply();

                if (destroyWorkingTex) {
                    Destroy(workingTexture);
                }
            }
            catch (System.Exception e) {
                Debug.LogError(e);

                Color[] clear =
                    new Color[_texWidth * _texHeight];

                _revealTexture.SetPixels(clear);
                _revealTexture.Apply();
            }

            Vector2 pivotNorm =
                new Vector2(
                    _pivotPixels.x / _texWidth,
                    _pivotPixels.y / _texHeight);

            float adjustedPPU =
                sourceSprite.pixelsPerUnit *
                ((float)_texWidth / originalWidth);

            _pixelsPerUnit = adjustedPPU;

            Sprite newSprite =
                Sprite.Create(
                    _revealTexture,
                    new Rect(
                        0,
                        0,
                        _texWidth,
                        _texHeight),
                    pivotNorm,
                    adjustedPPU);

            _spriteRenderer.sprite = newSprite;
        }

        public void ApplyScratch(Vector3 worldPosition, float worldRadius) {
            if (!_isInitialized)
                InitTexture();

            ApplyScratchSegment(
                worldPosition,
                worldPosition,
                worldRadius);
        }

        public void ApplyScratchSegment(Vector3 startWorldPos, Vector3 endWorldPos, float worldRadius) {
            if (!_isInitialized)
                InitTexture();

            _scratchQueue.Enqueue(
                new ScratchSegment {
                    start = startWorldPos,
                    end = endWorldPos,
                    radius = worldRadius
                });
        }

        public bool HasPendingScratches() {
            return _scratchQueue.Count > 0;
        }

        private void ProcessBatchedScratches() {
            if (Time.time < _lastProcessTime + PROCESS_INTERVAL)
                return;

            _lastProcessTime = Time.time;

            while (_scratchQueue.Count > 0) {
                ScratchSegment seg = _scratchQueue.Dequeue();
                RevealSegment(seg.start, seg.end, seg.radius);
            }

            _revealTexture.Apply(false);
            CalculateRevealPercent();

        }

        private void RevealSegment(Vector3 startWorld, Vector3 endWorld, float radiusWorld) {
            Vector2 p0 = WorldToTex(startWorld);
            Vector2 p1 = WorldToTex(endWorld);

            float scale =
                (transform.lossyScale.x +
                 transform.lossyScale.y) * 0.5f;

            if (scale < 0.001f)
                scale = 1f;

            int radius =
                Mathf.RoundToInt(
                    radiusWorld *
                    _pixelsPerUnit /
                    scale *
                    _scratchScale);

            Color[] pixels =
                _revealTexture.GetPixels();

            float softR =
                radius * (1f - _softness);

            for (int y = 0; y < _texHeight; y++) {
                for (int x = 0; x < _texWidth; x++) {
                    Vector2 pixelPos =
                        new Vector2(x, y);

                    Vector2 line =
                        p1 - p0;

                    float lineLenSq =
                        line.sqrMagnitude;

                    float t =
                        lineLenSq < 0.001f
                        ? 0
                        : Mathf.Clamp01(
                            Vector2.Dot(
                                pixelPos - p0,
                                line) / lineLenSq);

                    Vector2 nearest =
                        p0 + t * line;

                    float dist =
                        Vector2.Distance(
                            pixelPos,
                            nearest);

                    if (dist > radius)
                        continue;

                    int index =
                        y * _texWidth + x;

                    float reveal =
                        1f;

                    if (dist > softR &&
                        radius > softR) {
                        reveal =
                            1f -
                            ((dist - softR) /
                            (radius - softR));
                    }

                    reveal =
                        Mathf.Clamp01(reveal);

                    float targetAlpha =
                        _originalPixels[index].a *
                        reveal;

                    if (targetAlpha >
                        pixels[index].a) {
                        pixels[index] =
                            _originalPixels[index];

                        pixels[index].a =
                            Mathf.Max(
                                pixels[index].a,
                                targetAlpha);
                    }
                }
            }

            _revealTexture.SetPixels(pixels);
        }

        private Vector2 WorldToTex(Vector3 worldPos) {
            Vector3 local =
                transform.InverseTransformPoint(worldPos);

            float x =local.x * _pixelsPerUnit + _pivotPixels.x;

            float y = local.y * _pixelsPerUnit + _pivotPixels.y;

            return new Vector2(x, y);
        }

        public void RevealAll() {
            if (!_isInitialized)
                InitTexture();

            _revealTexture.SetPixels(_originalPixels);

            _revealTexture.Apply(false);

            _revealPercent = 1f;
        }

        private void CalculateRevealPercent() {
            Color[] pixels = _revealTexture.GetPixels();

            float currentAlpha = 0f;
            float maxAlpha = 0f;

            for (int i = 0; i < pixels.Length; i++) {
                float originalAlpha = _originalPixels[i].a;

                if (originalAlpha <= 0.01f)
                    continue;

                currentAlpha += pixels[i].a;
                maxAlpha += originalAlpha;
            }

            _revealPercent =
                maxAlpha > 0f
                ? currentAlpha / maxAlpha
                : 0f;
        }

        private void OnDestroy() {
            if (_revealTexture != null) {
                if (Application.isPlaying)
                    Destroy(_revealTexture);
                else
                    DestroyImmediate(_revealTexture);
            }
        }
    }
}