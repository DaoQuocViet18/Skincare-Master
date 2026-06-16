using Game.Systems.Interaction;
using System.Collections.Generic;
using UnityEngine;

namespace SkinCare {
    [RequireComponent(typeof(SpriteRenderer))]
    public class SkinScratchable : MonoBehaviour, IScratchable {
        [Header("Settings")]
        [Range(0f, 1f)]
        [SerializeField] private float _softness = 0.5f;
        [SerializeField] private float _scratchScale = 1.0f;

        [Header("Visuals")]
        [SerializeField] private bool _enableRim = true;
        [SerializeField] private Color _rimColor = new Color(0.2f, 0.1f, 0f, 1f);
        [SerializeField] private float _rimWidth = 5f;
        [SerializeField] private float _rimSmoothness = 1.5f;

        [Header("Lighting (Shadows)")]
        [SerializeField] private Vector2 _shadowDirection = new Vector2(0f, 1f);
        [Header("Performance")]
        [SerializeField] private int _maxTextureSize = 512;

        private SpriteRenderer _spriteRenderer;
        private Texture2D _scratchTexture;
        private Color[] _originalPixels;

        private float _lastProcessTime;
        private const float PROCESS_INTERVAL = 0.033f;
        private Vector2 _normalizedShadowDir;

        private int _texWidth;
        private int _texHeight;
        private float _pixelsPerUnit;
        private Vector2 _pivotPixels;

        private Color _rimColorFull;

        private float _scratchPercent;

        private bool _isInitialized;

        public bool IsInitialized => _isInitialized;
        public float ScratchPercent => _scratchPercent;


        private void Awake() {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _rimColorFull = _rimColor;

            if (_spriteRenderer.sprite == null) {
                enabled = false;
                return;
            }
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

            bool needsDownsample = originalWidth > _maxTextureSize || originalHeight > _maxTextureSize;

            if (needsDownsample) {
                float scale = Mathf.Min((float)_maxTextureSize / originalWidth, (float)_maxTextureSize / originalHeight);
                _texWidth = Mathf.Max(1, (int)(originalWidth * scale));
                _texHeight = Mathf.Max(1, (int)(originalHeight * scale));
            }
            else {
                _texWidth = originalWidth;
                _texHeight = originalHeight;
            }

            _pixelsPerUnit = sourceSprite.pixelsPerUnit;
            _pivotPixels = sourceSprite.pivot;

            if (needsDownsample) {
                float scale = (float)_texWidth / originalWidth;
                _pivotPixels = new Vector2(_pivotPixels.x * scale, _pivotPixels.y * scale);
            }

            _scratchTexture = new Texture2D(_texWidth, _texHeight, TextureFormat.RGBA32, false);
            _scratchTexture.filterMode = sourceSprite.texture.filterMode;
            _scratchTexture.wrapMode = TextureWrapMode.Clamp;

            try {
                Color[] sourcePixels;
                Texture2D workingTexture = sourceSprite.texture;
                bool destroyWorkingTex = false;

                // Eğer görselin Read/Write ayarı kapalıysa texture.GetPixels() hata fırlatır ve görseli siler.
                // RenderTexture kullanarak bu durumu aşıyoruz:
                if (!workingTexture.isReadable) {
                    RenderTexture rt = RenderTexture.GetTemporary(workingTexture.width, workingTexture.height, 0, RenderTextureFormat.Default, RenderTextureReadWrite.sRGB);
                    Graphics.Blit(workingTexture, rt);
                    RenderTexture prevRt = RenderTexture.active;
                    RenderTexture.active = rt;
                    Texture2D readableTex = new Texture2D(workingTexture.width, workingTexture.height, TextureFormat.RGBA32, false);
                    readableTex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
                    readableTex.Apply();
                    RenderTexture.active = prevRt;
                    RenderTexture.ReleaseTemporary(rt);

                    workingTexture = readableTex;
                    destroyWorkingTex = true;
                }

                if (needsDownsample) {
                    Color[] originalPixels = workingTexture.GetPixels(
                        (int)sourceRect.x,
                        (int)sourceRect.y,
                        (int)sourceRect.width,
                        (int)sourceRect.height
                    );

                    sourcePixels = new Color[_texWidth * _texHeight];
                    float xRatio = (float)sourceRect.width / _texWidth;
                    float yRatio = (float)sourceRect.height / _texHeight;

                    for (int y = 0; y < _texHeight; y++) {
                        int srcY = Mathf.FloorToInt(y * yRatio);
                        for (int x = 0; x < _texWidth; x++) {
                            int srcX = Mathf.FloorToInt(x * xRatio);
                            sourcePixels[y * _texWidth + x] = originalPixels[srcY * (int)sourceRect.width + srcX];
                        }
                    }
                }
                else {
                    sourcePixels = workingTexture.GetPixels(
                        (int)sourceRect.x,
                        (int)sourceRect.y,
                        (int)sourceRect.width,
                        (int)sourceRect.height
                    );
                }

                if (destroyWorkingTex) {
                    Destroy(workingTexture);
                }

                _originalPixels = new Color[sourcePixels.Length];
                System.Array.Copy(sourcePixels, _originalPixels,sourcePixels.Length);

                _scratchTexture.SetPixels(sourcePixels);
                _scratchTexture.Apply();
            }
            catch (System.Exception e) {
                Debug.LogError($"ScratchableSurface InitTexture Error: {e.Message}");
                Color[] clearPixels = new Color[_texWidth * _texHeight];
                for (int i = 0; i < clearPixels.Length; i++)
                    clearPixels[i] = Color.clear; // Hata durumunda texture siliniyordu!
                _scratchTexture.SetPixels(clearPixels);
                _scratchTexture.Apply();
            }

            Vector2 pivotNorm = new Vector2(_pivotPixels.x / _texWidth, _pivotPixels.y / _texHeight);

            float adjustedPPU = sourceSprite.pixelsPerUnit * ((float)_texWidth / originalWidth);
            _pixelsPerUnit = adjustedPPU;

            Sprite newSprite = Sprite.Create(
                _scratchTexture,
                new Rect(0, 0, _texWidth, _texHeight),
                pivotNorm,
                adjustedPPU,
                0,
                SpriteMeshType.FullRect
            );

            _spriteRenderer.sprite = newSprite;

            _normalizedShadowDir = _shadowDirection.normalized;
        }

        private struct ScratchSegment {
            public Vector3 start;
            public Vector3 end;
            public float radius;
        }

        private Queue<ScratchSegment> _scratchQueue = new Queue<ScratchSegment>();

        public void ApplyScratch(Vector3 worldPosition, float worldRadius) {
            if (!_isInitialized)
                InitTexture();

            ApplyScratchSegment(worldPosition, worldPosition, worldRadius);
        }

        public void ApplyScratchSegment(Vector3 startWorldPos, Vector3 endWorldPos, float worldRadius) {
            if (!_isInitialized)
                InitTexture();

            _scratchQueue.Enqueue(new ScratchSegment { start = startWorldPos, end = endWorldPos, radius = worldRadius });
        }

        public bool HasPendingScratches() => _scratchQueue.Count > 0;

        public void ProcessBatchedScratches() {
            if (Time.time < _lastProcessTime + PROCESS_INTERVAL)
                return;
            _lastProcessTime = Time.time;

            if (_scratchQueue.Count == 0)
                return;

            int minX = _texWidth, maxX = 0;
            int minY = _texHeight, maxY = 0;

            List<(Vector2 p0, Vector2 p1, int r)> segments = new List<(Vector2, Vector2, int)>();

            float scale = (transform.lossyScale.x + transform.lossyScale.y) * 0.5f;
            if (scale < 0.001f)
                scale = 1f;

            while (_scratchQueue.Count > 0) {
                var seg = _scratchQueue.Dequeue();
                Vector2 p0 = WorldToTex(seg.start);
                Vector2 p1 = WorldToTex(seg.end);

                float pixelRadius = (seg.radius * _pixelsPerUnit) / scale;
                pixelRadius *= _scratchScale;
                int r = Mathf.Max(1, (int)pixelRadius);

                segments.Add((p0, p1, r));

                int margin = r + (int)_rimWidth + 2;
                minX = Mathf.Min(minX, (int)Mathf.Min(p0.x, p1.x) - margin);
                maxX = Mathf.Max(maxX, (int)Mathf.Max(p0.x, p1.x) + margin);
                minY = Mathf.Min(minY, (int)Mathf.Min(p0.y, p1.y) - margin);
                maxY = Mathf.Max(maxY, (int)Mathf.Max(p0.y, p1.y) + margin);
            }

            minX = Mathf.Clamp(minX, 0, _texWidth);
            maxX = Mathf.Clamp(maxX, 0, _texWidth);
            minY = Mathf.Clamp(minY, 0, _texHeight);
            maxY = Mathf.Clamp(maxY, 0, _texHeight);

            int width = maxX - minX;
            int height = maxY - minY;

            if (width <= 0 || height <= 0)
                return;

            Color[] block = _scratchTexture.GetPixels(minX, minY, width, height);
            bool modified = false;

            foreach (var seg in segments) {
                if (ApplyOptimizedSegmentToBlock(block, minX, minY, width, height, seg.p0, seg.p1, seg.r)) {
                    modified = true;
                }
            }

            if (modified) {
                _scratchTexture.SetPixels(minX, minY, width, height, block);
                _scratchTexture.Apply(false);
                CalculateScratchPercent();
            }
        }

        private bool ApplyOptimizedSegmentToBlock(Color[] block, int bMinX, int bMinY, int bWidth, int bHeight, Vector2 p0, Vector2 p1, int r) {
            bool modified = false;

            Vector2 lineDir = p1 - p0;
            float lineLenSq = lineDir.sqrMagnitude;
            float rimWidth = _enableRim ? _rimWidth : 0f;
            float totalR = r + rimWidth + _rimSmoothness;
            float totalRSq = totalR * totalR;
            float softR = r * (1f - _softness);

            int sMinX = Mathf.Max(0, (int)(Mathf.Min(p0.x, p1.x) - totalR) - bMinX);
            int sMaxX = Mathf.Min(bWidth - 1, (int)(Mathf.Max(p0.x, p1.x) + totalR) - bMinX);
            int sMinY = Mathf.Max(0, (int)(Mathf.Min(p0.y, p1.y) - totalR) - bMinY);
            int sMaxY = Mathf.Min(bHeight - 1, (int)(Mathf.Max(p0.y, p1.y) + totalR) - bMinY);

            for (int ly = sMinY; ly <= sMaxY; ly++) {
                int gy = bMinY + ly;
                for (int lx = sMinX; lx <= sMaxX; lx++) {
                    int gx = bMinX + lx;
                    Vector2 pixelPos = new Vector2(gx, gy);

                    float t = lineLenSq < 0.001f ? 0 : Mathf.Clamp01(Vector2.Dot(pixelPos - p0, lineDir) / lineLenSq);
                    Vector2 nearestPoint = p0 + t * lineDir;
                    float distSq = (pixelPos - nearestPoint).sqrMagnitude;

                    if (distSq > totalRSq)
                        continue;

                    int idx = ly * bWidth + lx;
                    Color current = block[idx];
                    if (current.a <= 0.01f)
                        continue;

                    float dist = Mathf.Sqrt(distSq);

                    if (_enableRim) {
                        float outerEdge = r + rimWidth;
                        float rt = Mathf.Clamp01((outerEdge - dist) / _rimSmoothness);
                        rt = rt * rt * (3f - 2f * rt);

                        if (rt > 0) {
                            float invDist = 1f / (dist + 0.001f);
                            Vector2 dirToCenter = (nearestPoint - pixelPos) * invDist;
                            float lightWeight = Vector2.Dot(dirToCenter, -_normalizedShadowDir);
                            float intensity = lightWeight > 0 ? lightWeight * lightWeight : 0f;

                            block[idx] = Color.Lerp(current, _rimColorFull, rt * intensity);
                            block[idx].a = current.a;
                            current = block[idx];
                        }
                    }

                    if (dist <= r) {
                        float newAlpha = 0f;
                        if (dist > softR && r > softR) {
                            newAlpha = current.a * ((dist - softR) / (r - softR));
                        }

                        if (newAlpha < current.a) {
                            block[idx].a = newAlpha;
                            modified = true;
                        }
                    }
                }
            }
            return modified;
        }

        private Vector2 WorldToTex(Vector3 wPos) {
            Vector3 loc = transform.InverseTransformPoint(wPos);
            float x = (loc.x * _pixelsPerUnit) + _pivotPixels.x;
            float y = (loc.y * _pixelsPerUnit) + _pivotPixels.y;
            return new Vector2(x, y);
        }

        public void ScratchAll() {
            if (!_isInitialized)
                InitTexture();

            Color[] pixels = _scratchTexture.GetPixels();

            for (int i = 0; i < pixels.Length; i++) {
                pixels[i].a = 0f;
            }

            _scratchTexture.SetPixels(pixels);
            _scratchTexture.Apply(false);

            _scratchPercent = 1f;
        }

        private void CalculateScratchPercent() {
            Color[] pixels = _scratchTexture.GetPixels();

            float scratchedAlpha = 0f;
            float totalAlpha = 0f;

            for (int i = 0; i < pixels.Length; i++) {
                float originalAlpha = _originalPixels[i].a;

                if (originalAlpha <= 0.01f)
                    continue;

                scratchedAlpha += originalAlpha - pixels[i].a;

                totalAlpha += originalAlpha;
            }

            _scratchPercent =
                totalAlpha > 0f
                ? scratchedAlpha / totalAlpha
                : 0f;
        }


        private void OnDestroy() {
            if (_scratchTexture != null) {
                if (Application.isPlaying)
                    Destroy(_scratchTexture);
                else
                    DestroyImmediate(_scratchTexture);
                _scratchTexture = null;
            }
        }
    }
}
