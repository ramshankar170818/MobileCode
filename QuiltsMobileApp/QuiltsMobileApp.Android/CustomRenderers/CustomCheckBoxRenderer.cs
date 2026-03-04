using Android.Content;
using Xamarin.Forms;
using Xamarin.Forms.Platform.Android;
//[assembly: ExportRenderer(typeof(CheckBox), typeof(CustomCheckBoxRenderer))]
namespace QuiltsMobileApp.Droid.CustomRenderers
{
    public class CustomCheckBoxRenderer : ViewRenderer<Xamarin.Forms.CheckBox, Android.Widget.CheckBox>
    {
        protected override void OnElementChanged(ElementChangedEventArgs<CheckBox> e)
        {
            base.OnElementChanged(e);
            Android.Widget.CheckBox checkBox = new Android.Widget.CheckBox(Context);
            checkBox.SetButtonDrawable(Resource.Drawable.custom_checkbox);
            checkBox.Tag = this;

            SetNativeControl(checkBox);
        }

    }
}
