using System;
using Legion.Enums;

namespace Legion.Models
{
    public class Game {
        private string _name; // get set
        private string _installDir; // get set
        private readonly int _id; // get
        private readonly ESource _source; // get

        #region get/set
        public string Name { get{return _name;} set{_name = value;}}
        public string InstallDir { get{return _installDir;} set{_installDir = value;}}
        public int Id { get{return _id;} }
        public ESource Source { get{return _source;} }
        #endregion

        public Game(string name, string installDir, int id, ESource source) {
            if (name == " " || name == null)
                throw new ArgumentNullException("name is empty!");

            _name = name;
            _installDir = installDir;
            _id = id;
            _source = source;
        }

        public void Launch()
        {
            _source.LaunchGame(InstallDir, Id);
        }

        public override string ToString() => Name;
    }
}