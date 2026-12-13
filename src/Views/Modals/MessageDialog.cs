using Terminal.Gui.Views;
using Terminal.Gui.App;
using System.Diagnostics.Metrics;

namespace Legion.Views.Modals
{
    public class MessageDialog : ModalDialog
    {
        public MessageDialog(IApplication app, string title, string message) : base(app, title)
        {
            Add(new Label {
                Text = message
            });
        }

        ///<summary>
        /// Use this to display a warning message on the screen
        /// </summary>
        public static void Show(IApplication app, string title, string message)
        {
            using var dialog = new MessageDialog(app, title, message);

            app.Run(dialog);
        }
    }
}