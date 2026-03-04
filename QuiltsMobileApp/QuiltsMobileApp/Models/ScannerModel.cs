using QuiltsMobileApp.Helpers;
using Scandit.DataCapture.Barcode.Capture.Unified;
using Scandit.DataCapture.Barcode.Data.Unified;
using Scandit.DataCapture.Core.Capture.Unified;
using Scandit.DataCapture.Core.Source.Unified;
using Scandit.DataCapture.Core.UI.Viewfinder.Unified;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using Camera = Scandit.DataCapture.Core.Source.Unified.Camera;

namespace QuiltsMobileApp.Models
{
    public class ScannerModel : ObservableObjects
    {
        // Enter your Scandit License key here.
        // Your Scandit License key is available via your Scandit SDK web account.
        public const string SCANDIT_LICENSE_KEY = "AXI1fLaBIvZcF/z9VUMBxcJFsp0T2nPmCVNSJmpeV1Hwb7aA92RLbm4lCsCaSsgcuWYbQD4VGEvrehrNPXJ9fggiy46ncMDSdgmLt9dboTHNS03ajXYQ79Fc+tKcVrX7lEX807RuIrb9X/svCjuDsLYZphR7MFsLrAUchEt7AHJaUllqjkgx8o+WpNZUvLi548NNcrVKkgVEv1w7cVdbCPAI6HvTZE8n0JNuvaSR7ei4IFC/NJukLDzmO7QocBdBPWn0MDtphaORA+in2mWY0vLENjSOhHhtf+IYLUuuYa/DHUZf+OJvI/aS1bBR5Ajehs7MArBqWOo4fjmaEUIIx82Vm13DkyEZcIidEC/1R5JXncwbxsMJzskT0pY1gxMQPDbrnks0C6zwRhWRocFMb/OEg31sQt2xhG3mMLUhTxNN9rwd+VnfyJ8efkzml8t7ID486ELGSApxaOztmsMpGU03pTqmYUGweHIFds0C7qxmqeDdQCj6fcokweQ34GQzWzlOCS0AdxEh36m2Sc+UXm85S5Q7Xbc9Jv6erxF56Qzn8FWMGWBgWmozDRmlUmbfKI0ZIy37oNW5gZEKjbkV590hVXlzw/U+3LuIHdEftQiZN65ifQEKPmbAr7e63ifblgdxym75+OAUKIGaCK7vDL6hVQdfiNsDvj6XnWiIz8mXKBWSBnrVj1XhFiP66n7j+d/vQkyz1ht4x9IMdk8vW8xL2dIPNHtvtKPt26WsQXl2x30ZQXvO9OUXf8V4M6GEusqnp9FAe+PY37rBriwPrpNt+4j62myq62ivxmJU1WX2Jea21YE2yg+ptoH7NPgRvQ7D3HnwUrCU/ffwkA==";

        private static Lazy<ScannerModel> instance = new Lazy<ScannerModel>(() => new ScannerModel(CameraPosition.WorldFacing), LazyThreadSafetyMode.PublicationOnly);

        public static ScannerModel Instance { get; set; } = instance.Value;

        private ScannerModel(CameraPosition cameraPosition)
        {
            try
            {
                this.CurrentCamera = Camera.GetCamera(cameraPosition);
                this.CurrentCamera?.ApplySettingsAsync(this.CameraSettings);

                // Create data capture context using your license key and set the camera as the frame source.
                this.DataCaptureContext = DataCaptureContext.ForLicenseKey(SCANDIT_LICENSE_KEY);
                this.DataCaptureContext.SetFrameSourceAsync(this.CurrentCamera);

                // The barcode capturing process is configured through barcode capture settings
                // which are then applied to the barcode capture instance that manages barcode recognition.
                this.BarcodeCaptureSettings = BarcodeCaptureSettings.Create();

                // The settings instance initially has all types of barcodes (symbologies) disabled.
                // For the purpose of this sample we enable a very generous set of symbologies.
                // In your own app ensure that you only enable the symbologies that your app requires as
                // every additional enabled symbology has an impact on processing times.
                HashSet<Symbology> symbologies = new HashSet<Symbology>
            {
                Symbology.Ean13Upca,
                Symbology.Ean8,
                Symbology.Upce,
                Symbology.Qr,
                Symbology.DataMatrix,
                Symbology.Code39,
                Symbology.Code128,
                Symbology.InterleavedTwoOfFive,
            };

                this.BarcodeCaptureSettings.EnableSymbologies(symbologies);
                this.BarcodeCapture = BarcodeCapture.Create(this.DataCaptureContext, this.BarcodeCaptureSettings);
            }
            catch (Exception e)
            {
            }

        }

        public static void FlipCamera(CameraPosition newCameraPosition)
        {
            instance = new Lazy<ScannerModel>(() => new ScannerModel(newCameraPosition), LazyThreadSafetyMode.PublicationOnly);
            Instance = instance.Value;
        }

        #region DataCaptureContext

        private DataCaptureContext dataCaptureContext;
        public DataCaptureContext DataCaptureContext
        {
            get { return this.dataCaptureContext; }
            set
            {
                this.dataCaptureContext = value;
                this.OnPropertyChanged(nameof(DataCaptureContext));
            }
        }
        #endregion

        #region CamerSettings
        private Camera currentCamera;
        public Camera CurrentCamera
        {
            get { return this.currentCamera; }
            set
            {
                this.currentCamera = value;
                this.OnPropertyChanged(nameof(CurrentCamera));
            }
        }
        public CameraSettings CameraSettings { get; } = BarcodeCapture.RecommendedCameraSettings;
        #endregion

        #region BarcodeCapture
        public BarcodeCapture BarcodeCapture { get; private set; }
        public BarcodeCaptureSettings BarcodeCaptureSettings { get; private set; }


        #endregion
    }
}
