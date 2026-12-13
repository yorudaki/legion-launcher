using System;
using Legion.Enums;

namespace Legion.Models
{
    public class Game {
        public string Name {get; set;} = "";
        public string InstallDir;
        public int Id;
        private ESource _source;

        public Game(string name, string installDir, int id, ESource source) {
            if (name == " " || name == null)
                throw new ArgumentNullException("name is empty!");

            Name = name;
            InstallDir = installDir;
            Id = id;
            _source = source;
        }

        public ESource Source { get{return _source;} }

        public override string ToString() => Name;
    }
}