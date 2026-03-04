using QuiltsMobileApp.Controls;
using QuiltsMobileApp.iOS.CustomRenderer;
using UIKit;
using Microsoft.Maui.Controls.Compatibility.Platform.iOS;
using Foundation;
using System.ComponentModel;
using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Compatibility;
using Microsoft.Maui.Controls.Platform; // for Device.BeginInvokeOnMainThread

[assembly: ExportRenderer(typeof(CustomPicker), typeof(CustomPickerRenderer))]
namespace QuiltsMobileApp.iOS.CustomRenderer
{
    public class CustomPickerRenderer : PickerRenderer
    {
        protected override void OnElementChanged(ElementChangedEventArgs<Picker> e)
        {
            base.OnElementChanged(e);

            if (Control != null && e.OldElement == null)
            {
                ApplyCustomStyle();

                Control.EditingDidBegin += Control_EditingDidBegin;
                Control.EditingDidEnd += Control_EditingDidEnd;
            }
        }

        private void Control_EditingDidBegin(object sender, System.EventArgs e)
        {
            ResetPlaceholderIfNeeded();
        }

        private void Control_EditingDidEnd(object sender, System.EventArgs e)
        {
            ResetPlaceholderIfNeeded();
        }

        protected override void OnElementPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            base.OnElementPropertyChanged(sender, e);

            Debug.WriteLine($"Property changed: {e.PropertyName}");

            if ((e.PropertyName == Picker.SelectedIndexProperty.PropertyName && Element.SelectedIndex == -1) ||
                (e.PropertyName == Picker.SelectedItemProperty.PropertyName && Element.SelectedItem == null) ||
                e.PropertyName == Picker.ItemsSourceProperty.PropertyName)
            {
                // Delay to let native picker finish updates before clearing text
                Device.BeginInvokeOnMainThread(async () =>
                {
                    await Task.Delay(10);

                    if (Element.SelectedIndex == -1)
                    {
                        Control.Text = string.Empty;
                    }

                    ApplyCustomStyle();
                });
            }

            if (e.PropertyName == Picker.TitleProperty.PropertyName)
            {
                ApplyCustomStyle();
            }
        }

        private void ApplyCustomStyle()
        {
            var picker = Element as CustomPicker;
            if (picker == null || Control == null)
                return;

            Control.BorderStyle = UITextBorderStyle.None;
            Control.Layer.BorderWidth = 0;
            Control.Layer.BorderColor = UIColor.Clear.CGColor;
            Control.Layer.CornerRadius = 0;
            Control.BackgroundColor = UIColor.Clear;

            // Clear text here as fallback if no selection (also done delayed in property changed)
            if (Element.SelectedIndex == -1)
                Control.Text = string.Empty;

            ResetPlaceholderIfNeeded();

            if (!string.IsNullOrEmpty(picker.Image))
            {
                // var downarrow = UIImage.FromBundle(picker.Image);
                // Control.RightViewMode = UITextFieldViewMode.Always;
                // Control.RightView = new UIImageView(downarrow);
            }
            else
            {
                Control.RightView = null;
            }
        }

        private void ResetPlaceholderIfNeeded()
        {
            var picker = Element as CustomPicker;
            if (picker == null || Control == null)
                return;

            Debug.WriteLine($"ResetPlaceholderIfNeeded called - Control.Text: '{Control.Text}', Picker.Title: '{picker.Title}'");

            if (string.IsNullOrEmpty(Control.Text) && !string.IsNullOrEmpty(picker.Title))
            {
                Debug.WriteLine("Setting attributed placeholder");
                Control.AttributedPlaceholder = new NSAttributedString(
                    picker.Title,
                    foregroundColor: UIColor.FromRGB(143, 171, 201) // Matches your TitleColor="#8FABC9"
                );
            }
            else
            {
                Debug.WriteLine("Placeholder not set - text present or title empty");
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && Control != null)
            {
                Control.EditingDidBegin -= Control_EditingDidBegin;
                Control.EditingDidEnd -= Control_EditingDidEnd;
            }
            base.Dispose(disposing);
        }
    }
}
