using System.Collections.ObjectModel;

using Legion.Models;

using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;
using Terminal.Gui.Drawing;

namespace Legion.Views 
{
    public class GameList : FrameView
    {
        /// <returns>
        /// Returns a FrameView containing a ListView
        /// </returns>
        public GameList(Library lib)
        {
            var list = GetList(lib);

            SetFrameProperties();            
            Add(list);
        }

        private ListView GetList(Library lib)
        {
            List<Game> objList = lib.GetGames();
            ListView list = new();
            ObservableCollection<Game> observable = new (objList);

            SetListProperties(list);
            list.SetSource(observable);

            return list;
        }
        
        #region Properties
        private void SetFrameProperties()
        {
            string boxTitle = "Games";

            Title = boxTitle;
            X = Pos.Center();
            Y = 0;
            Width = 70;
            Height = Dim.Fill();
            BorderStyle = LineStyle.Single;

            SetScheme(new Scheme
            {
                Normal = new Terminal.Gui.Drawing.Attribute(Color.None, Color.None),
                Focus  = new Terminal.Gui.Drawing.Attribute(Color.Cyan, Color.None)
            });
        }

        private void SetListProperties(View view)
        {
            view.X = 0;
            view.Y = 0;
            view.Height = Dim.Fill();
            view.Width = Dim.Fill();

            Color textRegular = Color.BrightYellow;
            Color textFocus = Color.Black;
            Color bgRegular = Color.None;
            Color bgFocus = Color.White;

            view.SetScheme(new Scheme
            {
                Normal = new Terminal.Gui.Drawing.Attribute(textRegular, bgRegular),
                Focus  = new Terminal.Gui.Drawing.Attribute(textFocus, bgFocus)
            });
        }

        #endregion
    }
}