using Terminal.Gui.App;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace Legion.Views.Modals
{
    public class ModalDialog : Dialog
    {
        private readonly IApplication _app;

        protected ModalDialog(IApplication app, string title, int width = 50, int height = 15)
        {
            _app = app;
            Title = title;
            Width = width;
            Height = height;
            X = Pos.Center();
            Y = Pos.Center();
            Arrangement = ViewArrangement.Fixed;
//          SetScheme();
            
            Button accept = new Button {
                Title = "Ok",
                X = Pos.Center(),
                IsDefault = true
            };

            accept.Accepted += (sender, evnt) => {
                _app.RequestStop();
            };

            AddButton(accept);
        }
    }
}