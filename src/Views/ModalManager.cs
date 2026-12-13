using Terminal.Gui.App;
using Terminal.Gui.Drivers;
using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace Legion.Views
{
    public class ModalManager 
    {
        private readonly IApplication _app;
        private readonly Dictionary<KeyCode, Action> _bindings;
        private bool _isOpen;

        public ModalManager(IApplication app, View host)
        {
            _bindings = new();
            _app = app;
            host.KeyDown += (sender, evnt) =>
            {
                if (_isOpen) {return;}

                if (_bindings.TryGetValue(evnt.KeyCode, out var open)) {
                    open();
                    evnt.Handled = true;
                }
            };
        }
    
        #region bind method
        public ModalManager Bind<T> (
                                    Key key,
                                    Func<IApplication, T> factory,
                                    Action<T> onClosed = null ) where T : Dialog
        {
            _bindings[key.KeyCode] = () =>
            {
                _isOpen = true;
                try {
                    using T dialog = factory(_app);
                    _app.Run(dialog);

                    onClosed?.Invoke(dialog); // invokes if not null
                }
                finally { _isOpen = false; }
            };

            return this; // allows chaining binding calls
        }
        #endregion
    }
}