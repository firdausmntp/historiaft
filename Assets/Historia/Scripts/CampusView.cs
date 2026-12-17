using UnityEngine;
using UnityEngine.EventSystems;

namespace Historia
{
    public class CampusView : MonoBehaviour, IPointerDownHandler, IPointerUpHandler,
        IInitializePotentialDragHandler, IDragHandler, IScrollHandler
    {
        public Camera preview;
        public Transform turntable;
        public Transform[] models;
        public RectTransform stage;
        public GameObject backdrop;
        MaterialPropertyBlock skySettings;
        Renderer sky;
        Canvas canvas;

        public int Index { get; private set; }
        public float Zoom { get; private set; } = 1f;
        public bool PanMode { get; private set; }
        float markerWidth = 0.18f;
        Camera markerCamera;
        Vector3 markerOffset;
        float markerTilt;
        bool frameMarker;
        Vector2 pan, frameCenter;
        float unitsPerPixel;

        // Only pointers pressed on the model area may take part in a gesture.
        int? first, second;
        Vector2 a, b, lastA, lastB;
        float yaw;
        float elevation;
        float started;
        bool assembling;
        bool scanning;
        bool visible = true;
        Transform target;

        void Awake()
        {
            skySettings = new MaterialPropertyBlock();
            sky = backdrop.GetComponent<Renderer>();
            canvas = stage.GetComponentInParent<Canvas>();
        }

        public void Show(int index)
        {
            Index = index;
            for (int i = 0; i < models.Length; i++)
                models[i].gameObject.SetActive(i == Index);
            ResetView();
            StartAssembly();
        }

        void StartAssembly()
        {
            started = Time.unscaledTime;
            assembling = true;
        }

        public void ResetView()
        {
            CancelGesture();
            Zoom = 1f;
            pan = Vector2.zero;
            markerOffset = Vector3.zero;
            PanMode = false;
            frameMarker = scanning;
            markerTilt = 0;
            elevation = Index switch { 1 => -11, 2 => 15, 3 => 20, _ => 12 };
            yaw = scanning ? 0 : Index switch { 1 => -33, 2 => 6, 3 => 11, _ => -15 };
        }

        public void TogglePan()
        {
            CancelGesture();
            PanMode = !PanMode;
        }

        public void SetVisible(bool show)
        {
            if (!show) CancelGesture();
            visible = show;
            RefreshVisibility();
        }

        public void SetTracking(bool active, Transform marker, Camera camera = null, float width = 0.18f)
        {
            markerWidth = width;
            if (scanning != active)
            {
                scanning = active;
                ResetView();
            }
            markerCamera = camera;
            target = marker;
            preview.gameObject.SetActive(!scanning);
            backdrop.SetActive(!scanning);
            RefreshVisibility();
            CancelGesture();
            if (!scanning) turntable.position = Vector3.zero;
            StartAssembly();
        }

        void RefreshVisibility()
        {
            turntable.gameObject.SetActive(visible && (!scanning || target != null));
        }

        void OnDisable() => CancelGesture();
        void OnApplicationFocus(bool focused) { if (!focused) CancelGesture(); }
        public void CancelGesture() => first = second = null;

        public void OnInitializePotentialDrag(PointerEventData e)
        {
            if (e.pointerPress == gameObject) e.useDragThreshold = false;
        }

        public void OnPointerDown(PointerEventData e)
        {
            if (!visible || (scanning && !target)) return;
            if (!first.HasValue)
            {
                first = e.pointerId;
                a = e.position;
            }
            else if (!second.HasValue && first != e.pointerId)
            {
                second = e.pointerId;
                lastA = a;
                lastB = b = e.position;
            }
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (first == e.pointerId)
            {
                first = second;
                a = b;
                second = null;
            }
            else if (second == e.pointerId) second = null;
        }

        public void OnDrag(PointerEventData e)
        {
            if (second == e.pointerId) b = e.position;
            if (first != e.pointerId) return;
            a = e.position;
            if (second.HasValue) return;
            if (PanMode || e.button != PointerEventData.InputButton.Left)
            {
                MoveView(a - e.delta, a, 1);
                return;
            }
            yaw -= 180f * e.delta.x / Screen.width;
            float pitchDelta = 120f * e.delta.y / Mathf.Max(1, stage.rect.height * stage.lossyScale.y);
            if (scanning)
                markerTilt = Mathf.Clamp(markerTilt + pitchDelta, -65, 88);
            else
                elevation = Mathf.Clamp(elevation - pitchDelta, Index == 1 ? -12 : 5, 72);
        }

        public void OnScroll(PointerEventData e)
        {
            if (e.scrollDelta.y != 0)
                MoveView(e.position, e.position, e.scrollDelta.y > 0 ? 1.12f : 1 / 1.12f);
        }

        public void Magnify(float factor) => MoveView(frameCenter, frameCenter, factor, false);

        void MoveView(Vector2 from, Vector2 to, float factor, bool anchorOnMarker = true)
        {
            if (!visible || factor <= 0 || (scanning && !target)) return;
            float before = Zoom;
            Zoom = Mathf.Clamp(Zoom * factor, 0.65f, 5f);
            float ratio = Zoom / before;
            if (!scanning)
            {
                // Preserve the point under the pinch, even when zoom hits a limit.
                pan += unitsPerPixel * ((to - frameCenter) / ratio - (from - frameCenter));
                unitsPerPixel /= ratio;
                return;
            }

            // Project both fingers at the model's depth, even when the marker is edge-on.
            if (anchorOnMarker && markerCamera)
            {
                Vector3 center = MarkerCenter();
                float depth = markerCamera.WorldToScreenPoint(center).z;
                if (depth > 0)
                {
                    var start = markerCamera.ScreenToWorldPoint(new Vector3(from.x, from.y, depth));
                    var end = markerCamera.ScreenToWorldPoint(new Vector3(to.x, to.y, depth));
                    Vector3 delta = end - start + (center - start) * (ratio - 1);
                    markerOffset += Quaternion.Inverse(target.rotation) * delta;
                }
            }
            markerOffset = Vector3.ClampMagnitude(markerOffset, markerWidth * .8f * Mathf.Max(1, Zoom));
        }

        float PivotHeight => Index == 1 ? 4.5f : Index == 2 ? 2.4f : 1.88f;

        Vector3 MarkerCenter()
        {
            float height = .005f + PivotHeight * markerWidth / 15.3f;
            return target.position + target.rotation * (markerOffset + Vector3.up * height);
        }

        void LateUpdate()
        {
            // Combine both pointer updates once per frame so a parallel drag cannot rotate the model.
            if (second.HasValue && (a != lastA || b != lastB))
            {
                float previous = Vector2.Distance(lastA, lastB);
                float current = Vector2.Distance(a, b);
                MoveView((lastA + lastB) * .5f, (a + b) * .5f,
                    Mathf.Min(previous, current) > 12 ? current / previous : 1);
                lastA = a;
                lastB = b;
            }

            float elapsed = Time.unscaledTime - started;
            if (assembling)
            {
                var model = models[Index];
                for (int i = 0; i < model.childCount; i++)
                {
                    float t = Mathf.SmoothStep(0, 1, (elapsed - i * 0.18f) / 0.53f);
                    model.GetChild(i).localScale = new Vector3(1, Mathf.Max(0.001f, t), 1);
                }
                assembling = elapsed < (model.childCount - 1) * 0.18f + 0.53f;
            }
            float angle = yaw + 19 * (1 - Mathf.SmoothStep(0, 1, elapsed / 1.1f));
            if (scanning)
            {
                if (!target) return;
                if (frameMarker && markerCamera)
                {
                    // Frame the facade once. Subsequent camera movement must not undo a user's tilt.
                    Vector3 eye = markerCamera.transform.position - target.position;
                    float overhead = 90f - Vector3.Angle(target.up, eye);
                    markerTilt = Mathf.Clamp(overhead - 22f, 0, 68);
                    frameMarker = false;
                }
                float scale = markerWidth / 15.3f * Zoom;
                Quaternion tilt = Quaternion.AngleAxis(markerTilt, Vector3.right);
                Quaternion rotation = target.rotation * tilt * Quaternion.AngleAxis(angle, Vector3.up);
                // Tilt around the middle of the building, not the edge of the printed image.
                Vector3 position = MarkerCenter() - rotation * Vector3.up * (PivotHeight * scale);
                turntable.SetPositionAndRotation(position, rotation);
                turntable.localScale = Vector3.one * scale;
                return;
            }
            turntable.rotation = Quaternion.Euler(0, angle, 0);
            turntable.localScale = Vector3.one;
            PositionCamera();
        }

        public void PositionCamera()
        {
            // Keep the optical centre above or beside the story card.
            if (!canvas) canvas = stage.GetComponentInParent<Canvas>();
            Rect rect = RectTransformUtility.PixelAdjustRect(stage, canvas);
            if (rect.width < 1 || rect.height < 1) return;
            Vector2 center = RectTransformUtility.WorldToScreenPoint(null, stage.TransformPoint(rect.center));
            FrameView(center, rect.size * stage.lossyScale.x);
        }

        void FrameView(Vector2 center, Vector2 pixels)
        {
            frameCenter = center;
            float units = Index == 1 ? FrameDekanat(center, pixels) : FrameDiorama(center, pixels);
            unitsPerPixel = units;

            if (!sky) return;
            var floor = preview.WorldToViewportPoint(new Vector3(0, -2.9f, 0));
            var ellipse = new Vector4(floor.x, floor.y, 9.2f / units / preview.pixelWidth, 2.9f / units / preview.pixelHeight);
            skySettings.SetVector("_ShadowEllipse", visible ? ellipse : Vector4.zero);
            sky.SetPropertyBlock(skySettings);
        }

        float FrameDekanat(Vector2 center, Vector2 pixels)
        {
            const float distance = 19f;
            var rotation = Quaternion.Euler(elevation, 0, 0);
            var focus = Vector3.up * 4.5f;
            // Fit the corners of the forecourt and roof before the visitor zooms in.
            var view = Quaternion.Inverse(rotation);
            float units = 0;
            for (int i = 0; i < 8; i++)
            {
                bool roof = i >= 4;
                var corner = new Vector3(roof ? 4.1f : 5.7f, roof ? 9.1f : 0, roof ? 6.9f : 7.65f);
                if ((i & 1) == 0) corner.x *= -1;
                if ((i & 2) == 0) corner.z = roof ? -3.9f : -corner.z;
                Vector3 p = view * (turntable.rotation * corner - focus);
                float extent = Mathf.Max(Mathf.Abs(p.x) / pixels.x, Mathf.Abs(p.y) / pixels.y);
                units = Mathf.Max(units, 2.08f * extent * distance / (distance + p.z));
            }
            units /= Zoom;
            center += ViewOffset(units, pixels, new Vector2(5.5f, 4.3f));
            preview.transform.SetPositionAndRotation(focus + rotation * Vector3.back * distance, rotation);
            preview.orthographic = false;
            preview.fieldOfView = 2 * Mathf.Atan(preview.pixelHeight * units / (2 * distance)) * Mathf.Rad2Deg;
            var projection = Matrix4x4.Perspective(preview.fieldOfView, preview.aspect,
                preview.nearClipPlane, preview.farClipPlane);
            projection.m02 = 1 - 2 * center.x / preview.pixelWidth;
            projection.m12 = 1 - 2 * center.y / preview.pixelHeight;
            preview.projectionMatrix = projection;
            return units;
        }

        Vector2 ViewOffset(float units, Vector2 pixels, Vector2 radius)
        {
            // Permit inspection of the edges while keeping part of the model in reach.
            Vector2 limit = radius + pixels * (units * .18f);
            pan = Vector2.Min(limit, Vector2.Max(-limit, pan));
            return pan / units;
        }

        float FrameDiorama(Vector2 center, Vector2 pixels)
        {
            preview.ResetProjectionMatrix();
            preview.orthographic = true;
            const float width = 15.3f, depth = 12.6f;
            float sin = Mathf.Abs(turntable.right.z);
            float cos = Mathf.Abs(turntable.right.x);
            float projectedWidth = width * cos + depth * sin;
            float pitch = elevation * Mathf.Deg2Rad;
            float height = Index == 2 ? 5.6f : 4.5f;
            float projectedHeight = (width * sin + depth * cos) * Mathf.Sin(pitch)
                + height * Mathf.Cos(pitch);
            float frameWidth = Mathf.Max(18.6f, projectedWidth + 0.35f);
            float frameHeight = Mathf.Max(10.4f, projectedHeight + 0.6f);
            float units = Mathf.Max(frameWidth / pixels.x, frameHeight / pixels.y) / Zoom;
            center += ViewOffset(units, pixels, new Vector2(projectedWidth * .4f, projectedHeight * .4f));
            preview.orthographicSize = preview.pixelHeight * units / 2;
            var focus = Vector3.up * (Index == 2 ? 2.4f : 1.88f);
            var shift = new Vector3(preview.pixelWidth / 2f - center.x, preview.pixelHeight / 2f - center.y, 0) * units;
            preview.transform.rotation = Quaternion.Euler(elevation, 0, 0);
            preview.transform.position = focus + preview.transform.rotation * (shift + Vector3.back * 28);
            return units;
        }
    }
}
