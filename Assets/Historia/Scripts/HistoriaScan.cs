using UnityEngine;
using UnityEngine.UI;
using Vuforia;
#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Android;
#endif

namespace Historia
{
    public class HistoriaScan : MonoBehaviour
    {
        public GameObject arCamera;
        public CampusView campus;
        public Text status;
        public GameObject reticle;
        public GameObject retry;
        ImageTargetBehaviour[] observers;
        int active = -1;
        bool registered;
        HistoriaPage page;
        bool running;
        bool waitingPermission;
        float deadline;

        // The portrait photograph needs a narrower print area on A4.
        public static float WidthMetres(int index) => index == 1 ? 0.1125f : 0.18f;

        public void Begin()
        {
            if (running) return;
            page = GetComponent<HistoriaPage>();
            if (!page || page.markers == null || page.markers.Length == 0 ||
                page.markers.Length > campus.models.Length)
            {
                Fail("Periksa daftar marker. Pilih Tanpa AR.");
                return;
            }
            if (string.IsNullOrWhiteSpace(VuforiaConfiguration.Instance.Vuforia.LicenseKey))
            {
                Fail("Lisensi Vuforia belum diisi. Pilih Tanpa AR untuk menjelajah.");
                retry.SetActive(false);
                return;
            }
            observers = new ImageTargetBehaviour[page.markers.Length];
            running = true;
            waitingPermission = false;
            retry.SetActive(false);
            status.text = "Menyiapkan kamera...";
            campus.SetTracking(true, null);

#if UNITY_ANDROID && !UNITY_EDITOR
            if (!Permission.HasUserAuthorizedPermission(Permission.Camera))
            {
                RequestCameraPermission();
                return;
            }
#endif
            StartEngine();
        }

#if UNITY_ANDROID && !UNITY_EDITOR
        void RequestCameraPermission()
        {
            waitingPermission = true;
            status.text = "Meminta izin kamera...";
            var callbacks = new PermissionCallbacks();
            callbacks.PermissionGranted += _ =>
            {
                if (!running || !waitingPermission) return;
                waitingPermission = false;
                status.text = "Menyiapkan kamera...";
                StartEngine();
            };
            callbacks.PermissionDenied += _ => OnPermissionDenied();
            Permission.RequestUserPermission(Permission.Camera, callbacks);
        }

        void OnPermissionDenied()
        {
            if (!running || !waitingPermission) return;
            waitingPermission = false;
            Fail("Izin kamera diperlukan untuk mode AR. Periksa izin kamera lalu coba lagi.");
        }
#endif

        void StartEngine()
        {
            if (!running) return;
            deadline = Time.unscaledTime + 22;
            VuforiaApplication.Instance.OnVuforiaInitialized += Initialized;
            VuforiaApplication.Instance.OnVuforiaStarted += Register;
            arCamera.SetActive(true);
            var application = VuforiaApplication.Instance;
            if (application.IsRunning) Register();
            else if (!application.IsInitialized && VuforiaConfiguration.Instance.Vuforia.DelayedInitialization)
                application.Initialize();
        }

        void Update()
        {
            if (running && !waitingPermission && !registered && Time.unscaledTime > deadline)
                Fail("Kamera belum siap. Periksa izin kamera lalu coba lagi.");
        }

        void Initialized(VuforiaInitError error)
        {
            if (error != VuforiaInitError.NONE)
                Fail("Kamera AR gagal dimulai. Periksa izin kamera dan konfigurasi Vuforia.");
        }

        void Register()
        {
            if (!running || registered) return;
            var engine = arCamera.GetComponent<VuforiaBehaviour>();
            try
            {
                for (int i = 0; i < observers.Length; i++)
                {
                    var texture = page.markers[i];
                    if (!texture || !texture.isReadable)
                        throw new System.InvalidOperationException($"Foto marker {i + 1} tidak terbaca.");
                    observers[i] = engine.ObserverFactory.CreateImageTarget(
                        texture, WidthMetres(i), "Historia-" + texture.name);
                    if (!observers[i])
                        throw new System.InvalidOperationException($"Marker {texture.name} gagal dimuat.");
                }
                registered = true;
                foreach (var target in observers)
                    target.OnTargetStatusChanged += OnTarget;
                RefreshTarget();
            }
            catch (System.Exception error)
            {
                Debug.LogWarning(error.Message);
                Fail("Marker gagal dimuat. Pilih Tanpa AR atau coba lagi.");
            }
        }

        void OnTarget(ObserverBehaviour source, TargetStatus state)
        {
            if (running && registered) RefreshTarget();
        }

        void RefreshTarget()
        {
            // Keep the current target while visible, even if a second photo enters the frame.
            if (active >= 0 && observers[active].TargetStatus.Status == Status.TRACKED) return;
            int found = System.Array.FindIndex(observers, t => t && t.TargetStatus.Status == Status.TRACKED);
            reticle.SetActive(found < 0);
            status.text = found < 0 ? "Arahkan kamera ke satu foto marker" : "Marker terdeteksi";
            if (found == active) return;
            active = found;
            if (active < 0)
            {
                campus.SetTracking(true, null);
                return;
            }
            page.MarkerFound(active);
            campus.SetTracking(true, observers[active].transform, arCamera.GetComponent<Camera>(), WidthMetres(active));
        }

        void Fail(string message)
        {
            StopScanning();
            status.text = message;
            retry.SetActive(true);
        }

        public void StopScanning()
        {
            waitingPermission = false;
            if (running)
            {
                running = false;
                VuforiaApplication.Instance.OnVuforiaInitialized -= Initialized;
                VuforiaApplication.Instance.OnVuforiaStarted -= Register;
                registered = false;
                active = -1;
                for (int i = 0; i < observers.Length; i++)
                {
                    var target = observers[i];
                    if (!target) continue;
                    target.OnTargetStatusChanged -= OnTarget;
                    Destroy(target.gameObject);
                    observers[i] = null;
                }
                arCamera.SetActive(false);
            }
            reticle.SetActive(false);
            campus.SetTracking(false, null);
        }

        void OnDisable()
        {
            if (running) StopScanning();
        }
    }
}
