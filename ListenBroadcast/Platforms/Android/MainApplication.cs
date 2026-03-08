using Android.App;
using Android.Runtime;

namespace ListenBroadcast
{
    [Application]
    public class MainApplication : MauiApplication
    {
        public MainApplication(IntPtr handle, JniHandleOwnership ownership)
            : base(handle, ownership)
        {
        }

        protected override MauiApp CreateMauiApp() => (MauiApp)MauiProgram.CreateMauiApp();
    }
}
