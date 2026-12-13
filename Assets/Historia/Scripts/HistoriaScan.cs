using UnityEngine;
using UnityEngine.UI;
using Vuforia;

namespace Historia
{
    public class HistoriaScan : MonoBehaviour
    {
        public GameObject arCamera;
        public Texture2D marker;
        public CampusView campus;
        public Text status;
        public GameObject reticle;
        public GameObject retry;
        ImageTargetBehaviour observer;
        bool running;
        float deadline;

        public void Begin()
        {
            if (running) return;
            if (string.IsNullOrWhiteSpace(VuforiaConfiguration.Instance.Vuforia.LicenseKey))
            {
                Fail("Lisensi Vuforia belum diisi. Pilih Tanpa AR untuk menjelajah.");
                retry.SetActive(false);
                return;
            }
            running = true;
            retry.SetActive(false);
            status.text = "Menyiapkan kamera...";
            deadline = Time.unscaledTime + 22;
            campus.SetTracking(true, null);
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
            if (running && !observer && Time.unscaledTime > deadline)
                Fail("Kamera belum siap. Periksa izin kamera lalu coba lagi.");
        }

        void Initialized(VuforiaInitError error)
        {
            if (error != VuforiaInitError.NONE)
                Fail("Kamera AR gagal dimulai. Periksa izin kamera dan konfigurasi Vuforia.");
        }

        void Register()
        {
            if (!running || observer) return;
            var engine = arCamera.GetComponent<VuforiaBehaviour>();
            try
            {
                observer = engine.ObserverFactory.CreateImageTarget(marker, 0.18f, "AulaHistoria");
            }
            catch (System.Exception error)
            {
                Debug.LogWarning(error.Message);
            }
            if (!observer)
            {
                Fail("Marker gagal dimuat. Pilih Tanpa AR atau coba lagi.");
                return;
            }
            observer.OnTargetStatusChanged += OnTarget;
            OnTarget(observer, observer.TargetStatus);
        }

        void OnTarget(ObserverBehaviour source, TargetStatus state)
        {
            bool tracked = state.Status == Status.TRACKED;
            reticle.SetActive(!tracked);
            status.text = tracked ? "Marker terdeteksi" : "Arahkan kamera ke foto aula";
            campus.SetTracking(true, tracked ? source.transform : null, arCamera.GetComponent<Camera>());
        }

        void Fail(string message)
        {
            StopScanning();
            status.text = message;
            retry.SetActive(true);
        }

        public void StopScanning()
        {
            if (running)
            {
                running = false;
                VuforiaApplication.Instance.OnVuforiaInitialized -= Initialized;
                VuforiaApplication.Instance.OnVuforiaStarted -= Register;
                if (observer)
                {
                    observer.OnTargetStatusChanged -= OnTarget;
                    Destroy(observer.gameObject);
                    observer = null;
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
