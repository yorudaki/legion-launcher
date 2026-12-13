using Legion.Models;

using Terminal.Gui.App;
using Terminal.Gui.Views;
using Terminal.Gui.Drawing;
using Legion.Views.Modals;

namespace Legion.Views 
{
    public class MainWindow : Window
    {
        private IApplication _app;
        private Library _lib;

        public MainWindow(IApplication app) 
        {
            _app = app;
            var manager = new ModalManager(_app, this);
            
            InitLib();

            SetWindowProperties();
            Add(new GameList(_lib));
        }

        private void InitLib()
        {
            _lib = new Library();
            _lib.AddDirectory("/mnt/sata/Steam/", true);
            _lib.AddSteamGames();
        }

        #region Properties

        private void SetWindowProperties()
        {
            Color accent = Color.None;

            Title = "󰞇 Legion 󰞇";
            BorderStyle = LineStyle.None;

            SetScheme(new Scheme
            {
                Normal = new Terminal.Gui.Drawing.Attribute(accent, Color.None) // text/box, background
            });
        }
    
        #endregion
    }
}