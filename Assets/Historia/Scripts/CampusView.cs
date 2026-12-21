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
        public enum ArView { Free, Front, Left, Right, Back, Top }
        public ArView CurrentView { get; private set; }
        public bool HasMarker => scanning && target && markerCamera;
        public System.Action<int> SwipePhoto;
        public System.Action<Vector2> TapModel;
        bool tapCandidate;
        Vector2 press;
        float markerWidth = 0.18f;
        Camera markerCamera;
        Vector3 markerOffset;
        Vector2 pan, frameCenter;
        float unitsPerPixel;

        // Only pointers pressed on the model area may take part in a gesture.
        int? first, second;
        Vector2 a, b, lastA, lastB;
        float yaw;
        float elevation;
        float started;
        bool assembling;
        public bool IsAssembling => assembling;
        int lastTracked = -1;
        // Prefab order: forecourt, structure, roof, landscaping. Reveal geometry at
        // its original height so windows and roofs never stretch through the floor.
        static readonly (float Begin, float End)[] Phases = {
            (0, .14f), (.11f, .70f), (.67f, .86f), (.79f, 1)
        };
        readonly Renderer[] layers = new Renderer[Phases.Length];
        MaterialPropertyBlock construction;
        static readonly int Construction = Shader.PropertyToID("_Construction");
        bool scanning;
        bool visible = true;
        Transform target;

        void Awake()
        {
            skySettings = new MaterialPropertyBlock();
            construction = new MaterialPropertyBlock();
            sky = backdrop.GetComponent<Renderer>();
            canvas = stage.GetComponentInParent<Canvas>();
        }

        public void Show(int index)
        {
            if (assembling) Reveal(1);
            Index = index;
            for (int i = 0; i < models.Length; i++)
                models[i].gameObject.SetActive(i == Index);
            ResetView();
            if (!scanning) StartAssembly();
        }

        void StartAssembly()
        {
            started = Time.unscaledTime;
            var model = models[Index];
            for (int i = 0; i < layers.Length; i++)
                layers[i] = model.GetChild(i).GetComponent<Renderer>();
            Reveal(0);
        }

        void Reveal(float progress)
        {
            for (int i = 0; i < layers.Length; i++)
            {
                var layer = layers[i];
                var timing = Phases[i];
                float t = Mathf.InverseLerp(timing.Begin, timing.End, progress);
                layer.enabled = t > 0;
                if (t > 0 && t < 1)
                {
                    Bounds box = layer.localBounds;
                    float height = Mathf.Lerp(box.min.y, box.max.y, Mathf.SmoothStep(0, 1, t));
                    construction.SetVector(Construction, new Vector4(height, 1, 0, 0));
                    layer.SetPropertyBlock(construction);
                }
                else layer.SetPropertyBlock(null);

                // Props and lettering are separate meshes placed on their finished layer.
                Transform parent = layer.transform;
                for (int j = 0; j < parent.childCount; j++)
                {
                    var child = parent.GetChild(j).gameObject;
                    bool ready = progress >= (i == 0 ? .88f : timing.End);
                    if (child.activeSelf != ready) child.SetActive(ready);
                }
            }
            assembling = progress < 1;
        }

        public void ResetView()
        {
            CancelGesture();
            Zoom = 1f;
            pan = Vector2.zero;
            markerOffset = Vector3.zero;
            PanMode = false;
            // CoE opens at the corner so the entrance and side lettering are both visible.
            CurrentView = scanning && Index != 2 ? ArView.Front : ArView.Free;
            elevation = scanning ? 12f : Index switch { 1 => -11, 2 => 15, 3 => 20, _ => 12 };
            yaw = Index == 2 ? -148f : scanning ? 0 : Index switch { 1 => -33, 3 => 11, _ => -15 };
        }

        public void SelectArView(ArView view)
        {
            if (!HasMarker || view == ArView.Free) return;
            // A preset also recovers a building panned or zoomed out of the viewport.
            ResetView();
            CurrentView = view;
            // The CoE entrance faces +Z. Keep the plan aligned with the site sketch
            // in the top view and the sign on its -X (left) elevation.
            bool coe = Index == 2;
            yaw = view switch
            {
                ArView.Front => coe ? 180 : 0,
                ArView.Left => -90,
                ArView.Right => 90,
                ArView.Back => coe ? 0 : 180,
                _ => 0
            };
            if (view == ArView.Top) elevation = 90;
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
                if (assembling) Reveal(1);
                lastTracked = -1;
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
            if (HasMarker && lastTracked != Index)
            {
                lastTracked = Index;
                StartAssembly();
            }
        }

        void RefreshVisibility()
        {
            turntable.gameObject.SetActive(visible && (!scanning || target != null));
        }

        void OnDisable() => CancelGesture();
        void OnApplicationFocus(bool focused) { if (!focused) CancelGesture(); }
        public void CancelGesture()
        {
            first = second = null;
            tapCandidate = false;
        }

        public void OnInitializePotentialDrag(PointerEventData e)
        {
            if (e.pointerPress == gameObject) e.useDragThreshold = false;
        }

        public void OnPointerDown(PointerEventData e)
        {
            if (SwipePhoto == null && (!visible || (scanning && !target))) return;
            if (!first.HasValue)
            {
                first = e.pointerId;
                press = a = e.position;
                tapCandidate = e.button == PointerEventData.InputButton.Left;
            }
            else if (!second.HasValue && first != e.pointerId)
            {
                tapCandidate = false;
                second = e.pointerId;
                lastA = a;
                lastB = b = e.position;
            }
        }

        public void OnPointerUp(PointerEventData e)
        {
            if (first == e.pointerId)
            {
                bool single = tapCandidate;
                tapCandidate = false;
                first = second;
                a = b;
                second = null;
                if (!single) return;
                var delta = e.position - press;
                if (SwipePhoto != null)
                {
                    float threshold = stage.rect.width * stage.lossyScale.x * .12f;
                    if (Mathf.Abs(delta.x) > Mathf.Max(threshold, 1.4f * Mathf.Abs(delta.y)))
                        SwipePhoto(delta.x < 0 ? 1 : -1);
                }
                else if (delta.magnitude < TapSlop) TapModel?.Invoke(e.position);
            }
            else if (second == e.pointerId) second = null;
        }

        float TapSlop => 12f * stage.lossyScale.x;

        public void OnDrag(PointerEventData e)
        {
            if (SwipePhoto != null) return;
            if (tapCandidate && first == e.pointerId && TapModel != null)
            {
                if ((e.position - press).magnitude < TapSlop) return;
                tapCandidate = false;
            }
            if (second == e.pointerId) b = e.position;
            if (first != e.pointerId) return;
            a = e.position;
            if (second.HasValue) return;
            if (PanMode || e.button != PointerEventData.InputButton.Left)
            {
                MoveView(a - e.delta, a, 1);
                return;
            }
            CurrentView = ArView.Free;
            float width = Mathf.Max(1, stage.rect.width * stage.lossyScale.x);
            float height = Mathf.Max(1, stage.rect.height * stage.lossyScale.y);
            yaw = Mathf.Repeat(yaw - 240f * e.delta.x / width, 360f);
            float pitchDelta = 145f * e.delta.y / Mathf.Min(width, height);
            elevation = scanning
                ? Mathf.Clamp(elevation - pitchDelta, -12f, 90f)
                : Mathf.Clamp(elevation - pitchDelta, Index == 1 ? -12 : 5, 72);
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
            if (assembling) Reveal(elapsed / (scanning ? 2.35f : 1.1f));
            if (scanning)
            {
                if (!HasMarker) return;
                Vector3 center = MarkerCenter();
                Transform cameraTransform = markerCamera.transform;
                Vector3 sight = center - cameraTransform.position;
                if (Vector3.Dot(sight, cameraTransform.forward) <= 0f) return;
                // The marker anchors the pivot. A camera-relative orbit keeps the same
                // facade visible whether the photograph is on a monitor or a table.
                Quaternion facing = Quaternion.LookRotation(sight, cameraTransform.up);
                Quaternion rotation = facing * Quaternion.AngleAxis(-elevation, Vector3.right)
                    * Quaternion.AngleAxis(yaw, Vector3.up);
                float scale = markerWidth / 15.3f * Zoom;
                Vector3 position = center - rotation * Vector3.up * (PivotHeight * scale);
                turntable.SetPositionAndRotation(position, rotation);
                turntable.localScale = Vector3.one * scale;
                return;
            }
            float angle = yaw + 19 * (1 - Mathf.SmoothStep(0, 1, elapsed / 1.1f));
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

        // The model and camera have both finished moving when the page asks for its labels.
        public bool ProjectDetail(Vector3 point, Vector3 normal, out Vector2 local)
        {
            local = default;
            if (!visible || assembling || (scanning && !HasMarker)) return false;
            var camera = scanning ? markerCamera : preview;
            var model = models[Index];
            var world = model.TransformPoint(point);
            var toward = camera.orthographic ? -camera.transform.forward : (camera.transform.position - world).normalized;
            if (Vector3.Dot(model.TransformDirection(normal), toward) < .22f) return false;
            var screen = camera.WorldToScreenPoint(world);
            return screen.z > camera.nearClipPlane &&
                RectTransformUtility.ScreenPointToLocalPointInRectangle(stage, screen, null, out local);
        }

        void FrameView(Vector2 center, Vector2 pixels)
        {
            frameCenter = center;
            float units = Index == 1 ? FrameDekanat(center, pixels) : FrameDiorama(center, pixels);
            unitsPerPixel = units;

            if (!sky) return;
            var floor = preview.WorldToViewportPoint(new Vector3(0, Index == 1 ? -1.15f : -.5f, 0));
            float depth = 1.7f + Mathf.Abs(Mathf.Sin(elevation * Mathf.Deg2Rad)) * 7f;
            var ellipse = new Vector4(floor.x, floor.y, 9f / units / preview.pixelWidth, depth / units / preview.pixelHeight);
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
