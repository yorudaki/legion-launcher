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
        private ModalManager _manager;
        private Game? _selectedGame;

        public MainWindow(IApplication app) 
        {
            _app = app;
            _manager = new ModalManager(_app, this);
            InitLib();

            SetViewProperties();
            SetGamesList();

        }

        private void InitLib()
        {
            _lib = new Library();
            _lib.AddDirectory("/mnt/sata/Steam/", true);
            _lib.AddSteamGames();
        }

        #region Games List
        
        private void UpdateGame(Game? game)
        {
            _selectedGame = game;
        }

        #endregion

        #region Properties

        private void SetViewProperties()
        {
            Color accent = Color.None;

            Title = "󰞇 Legion 󰞇";
            BorderStyle = LineStyle.None;

            SetScheme(new Scheme
            {
                Normal = new Terminal.Gui.Drawing.Attribute(accent, Color.None) // text/box, background
            });

        }
    
        private void SetGamesList()
        {
            var gameList = new GameList(_lib);
            gameList.SelectionChanged += UpdateGame;
            gameList.GameAccepted += game => game?.Launch();
            Add(gameList);
        }
        
        #endregion
    }
}