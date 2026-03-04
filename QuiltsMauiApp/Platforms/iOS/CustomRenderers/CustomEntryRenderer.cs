using QuiltsMobileApp.Controls;
using QuiltsMobileApp.iOS.CustomRenderer;
using UIKit;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls.Compatibility.Platform.iOS;
using Microsoft.Maui.Controls.Platform;
using Foundation;
using Microsoft.Maui.Platform;
[assembly: ExportRenderer(typeof(CustomEntry), typeof(CustomEntryRenderer))]
namespace QuiltsMobileApp.iOS.CustomRenderer
{
    public class CustomEntryRenderer : EntryRenderer
    {
        protected override void OnElementChanged(ElementChangedEventArgs<Entry> e)
        {
            base.OnElementChanged(e);
            if (Control != null)
            {
                Control.BorderStyle = UITextBorderStyle.None;
                Control.BackgroundColor = UIColor.Clear;

                if (!string.IsNullOrEmpty(e.NewElement?.Placeholder))
                {
                    Control.AttributedPlaceholder = new NSAttributedString(
                        e.NewElement.Placeholder,
                        foregroundColor: Color.FromArgb("#8fabc9").ToPlatform()
                    );
                }
            }
        }
    }
}