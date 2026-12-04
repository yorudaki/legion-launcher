using System;
using System.Collections.ObjectModel;

using Legion.Models;
using Legion.Enums;
using Legion.Services;

using Terminal.Gui.App;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;
using Terminal.Gui.Drawing;

class Program {
    #region buffer

    static void EnterAltBuffer() {
        Console.Write("\x1b[?1049h");
        Console.CursorVisible = true;
        Console.Clear();
    }
    static void LeaveBuffer() {
        Console.Write("\x1b[?1049l");
        Console.CursorVisible = true;
    }

    #endregion
    #region user control
    
    static void ReadUserKey() {
        Console.ReadKey();
    }

    #endregion
    #region library control

    static bool AddNewGame(Library lib) {
        string name, path, choice;
        EGameSource source;

        Console.Write($"\nInsert game name: ");
        name = Console.ReadLine();

        Console.Write($"\nInsert game path: ");
        path = Console.ReadLine();

        Console.Write($"\nIs game an executable or AppImage? (1-2): ");
        choice = Console.ReadLine();

        source = choice switch {
            "1" => EGameSource.Exec,
            "2" => EGameSource.AppImage,
            _ => EGameSource.Exec
        };

        bool response = lib.AddGame(name, path, source);
        return response;
    }
    
    static List<Game> FillGamesList(){
        string dir = "/mnt/sata/Steam/";
        List<Game> gameList = new();
        gameList.Add(new Game("Jogo1", "dir", 67, EGameSource.Exec));
        return gameList;
    }
    
    #endregion
    #region draw elements

    private static View SideList(View anchorView) {

        string boxTitle = "Games";
        List<Game> objList = FillGamesList();
        var observable = new ObservableCollection<Game>(objList);

        var listView = new ListView {
            X = 0,
            Y = 0,
            Height = Dim.Fill(),
            Width = Dim.Fill(),
        };

        var frame = new FrameView {
            Title = boxTitle,
            X = Pos.Left(anchorView),
            Y = 0,
            Width = 50,
            Height = Dim.Fill(),
            BorderStyle = LineStyle.Single
        };
        frame.SetScheme(new Scheme
        {
            Normal = new Terminal.Gui.Drawing.Attribute(Color.None, Color.None),
            Focus  = new Terminal.Gui.Drawing.Attribute(Color.BrightYellow, Color.None)
        });
        listView.SetScheme(new Scheme
        {
            Normal = new Terminal.Gui.Drawing.Attribute(Color.BrightYellow, Color.None),
            Focus  = new Terminal.Gui.Drawing.Attribute(Color.Black, Color.White)
        });

        listView.SetSource(observable);
        frame.Add(listView);

        return frame;
    }

    private static Window MainWindow() {
        string title = "󰞇 Legion 󰞇";
        Color accent = Color.None;
        Window window = new () { Title = title };
        
        window.SetScheme(new Scheme
        {
            Normal = new Terminal.Gui.Drawing.Attribute(accent, Color.None)
        });

        return window;
    }
    
    #endregion
    public static void Main(string[] args) 
    {
        EnterAltBuffer();
        //

        using IApplication app = Application.Create();
        app.Init();
        
        Window window = MainWindow();
        window.Add(SideList(window));

        app.Run(window);
        
        //
        LeaveBuffer();
    }
}