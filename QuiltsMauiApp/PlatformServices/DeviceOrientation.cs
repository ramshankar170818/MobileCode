using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuiltsMobileApp.Interfaces;

namespace QuiltsMauiApp.PlatformServices
{
    public class DeviceOrientation : IDeviceOrientation
    {
        public void DisableRotation()
        {
#if ANDROID
            Platform.CurrentActivity.RequestedOrientation = Android.Content.PM.ScreenOrientation.Locked;
#endif
        }
        public void EnableRotation()
        {
#if ANDROID
            Platform.CurrentActivity.RequestedOrientation = Android.Content.PM.ScreenOrientation.Portrait;
#endif
        }
    }
}
