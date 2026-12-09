using Legion.Views;

using Terminal.Gui.App;
using Terminal.Gui.Views;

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
    public static void Main(string[] args)
    {
        using IApplication app = Application.Create();
        app.Init();
        
        using Window win = new MainWindow(app);
        app.Run(win);
    }
}