using QuiltsMobileApp.Helpers;
using QuiltsMobileApp.Models;
using Scandit.DataCapture.Barcode.Capture.Unified;
using Scandit.DataCapture.Barcode.Data.Unified;
using Scandit.DataCapture.Core.Capture.Unified;
using Scandit.DataCapture.Core.Data.Unified;
using Scandit.DataCapture.Core.Source.Unified;
using Scandit.DataCapture.Core.UI.Viewfinder.Unified;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;
using Camera = Scandit.DataCapture.Core.Source.Unified.Camera;

namespace QuiltsMobileApp.ViewModels
{
    public class ScanQRCodePageViewModel : ObservableObjects, IBarcodeCaptureListener
    {
        public EventHandler<string> Value;
        public INavigation Navigation { get; set; }

        private Camera camera;

        public Camera Camera
        {
            get { return this.camera; }
            set
            {
                this.camera = value;
                this.OnPropertyChanged(nameof(Camera));
            }
        }
        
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

        private BarcodeCapture barcodeCapture;

        public BarcodeCapture BarcodeCapture
        {
            get { return this.barcodeCapture; }
            set
            {
                this.barcodeCapture = value;
                this.OnPropertyChanged(nameof(BarcodeCapture));
            }
        }

        private IViewfinder viewfinder;

        public IViewfinder Viewfinder
        {
            get { return this.viewfinder; }
            set
            {
                this.viewfinder = value;
                this.OnPropertyChanged(nameof(Viewfinder));
            }
        }

        public ScanQRCodePageViewModel(INavigation navigation)
        {
            Navigation = navigation;
            Initialize();
            this.InitializeScanner();
            this.SubscribeToAppMessages();
        }

        public void Initialize()
        {
            Camera = ScannerModel.Instance.CurrentCamera;
            DataCaptureContext = ScannerModel.Instance.DataCaptureContext;
            BarcodeCapture = ScannerModel.Instance.BarcodeCapture;
        }

        public Task OnSleep()
        {
            return this.Camera?.SwitchToDesiredStateAsync(FrameSourceState.Off);
        }

        public async Task OnResumeAsync()
        {
            var permissionStatus = await Permissions.CheckStatusAsync<Permissions.Camera>();

            if (permissionStatus != PermissionStatus.Granted)
            {
                permissionStatus = await Permissions.RequestAsync<Permissions.Camera>();
                if (permissionStatus == PermissionStatus.Granted)
                {
                    await this.ResumeFrameSource();
                }
            }
            else
            {
                await this.ResumeFrameSource();
            }
        }

        public async Task FlipCamera(CameraPosition position)
        {
            await OnSleep();
            ScannerModel.FlipCamera(position);
            this.Initialize();
            InitializeScanner();
            await OnResumeAsync();
            return;
        }

        private void SubscribeToAppMessages()
        {
            MessagingCenter.Subscribe(this, App.MessageKeys.OnResume, callback: async (App app) => await this.OnResumeAsync());
            MessagingCenter.Subscribe(this, App.MessageKeys.OnSleep, callback: async (App app) => await this.OnSleep());
        }

        private void InitializeScanner()
        {
            this.BarcodeCapture.Enabled = true;
            // Register self as a listener to get informed whenever a new barcode got recognized.
            this.BarcodeCapture.AddListener(this);

            // Rectangular viewfinder with an embedded Scandit logo.
            // The rectangular viewfinder is displayed when the recognition is active and hidden when it is not.
            this.Viewfinder = new RectangularViewfinder(RectangularViewfinderStyle.Square, RectangularViewfinderLineStyle.Light);
        }

        private Task ResumeFrameSource()
        {
            // Switch camera on to start streaming frames.
            // The camera is started asynchronously and will take some time to completely turn on.
            return this.Camera?.SwitchToDesiredStateAsync(FrameSourceState.On);
        }

        public void OnBarcodeScanned(BarcodeCapture barcodeCapture, BarcodeCaptureSession session, IFrameData frameData)
        {
            if (!session.NewlyRecognizedBarcodes.Any())
            {
                return;
            }
            barcodeCapture.Enabled = false;
            
            Barcode barcode = session.NewlyRecognizedBarcodes[0];

            // Stop recognizing barcodes for as long as we are displaying the result. There won't be any new results until
            // the capture mode is enabled again. Note that disabling the capture mode does not stop the camera, the camera
            // continues to stream frames until it is turned off.

            // If you are not disabling barcode capture here and want to continue scanning, consider
            // setting the codeDuplicateFilter when creating the barcode capture settings to around 500
            // or even -1 if you do not want codes to be scanned more than once.

            // Get the human readable name of the symbology and assemble the result to be shown.
            SymbologyDescription description = new SymbologyDescription(barcode.Symbology);
            string result = barcode.Data;
            Device.BeginInvokeOnMainThread(async () =>
            {
                EventHandler<string> handler = Value;
                if (handler != null)
                {
                    handler(this, result);
                    await Navigation.PopAsync();
                }
            });

           //barcodeCapture.Enabled = true;
            //if (MessageService == null)
            //{
            //    MessageService = DependencyService.Get<IMessageService>();
            //}

            //MessageService.ShowAsync(result, () => barcodeCapture.Enabled = true);
        }

        public void OnObservationStarted(BarcodeCapture barcodeCapture)
        {
        }

        public void OnObservationStopped(BarcodeCapture barcodeCapture)
        {
        }

        public void OnSessionUpdated(BarcodeCapture barcodeCapture, BarcodeCaptureSession session, IFrameData frameData)
        {
        }

    }
}
