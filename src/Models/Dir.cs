using System.IO;
namespace Legion.Models 
{
    public class Dir {
        private bool _isSteam;
        private string _path;
        
        ///<summary>
        /// If a steam directory would be added, ´path´ must be the path of '.../Steam/' directory.
        ///</summary>
        /// <exception cref="DirectoryNotFoundException">
        /// Thrown when informed path could not be found.
        /// </exception>
        public Dir(string path, bool isSteam = false) {
            _isSteam = isSteam;
            _path = TreatPath(path);
        }

        private string TreatPath(string path) {
            if (!Path.Exists(path))
                throw new DirectoryNotFoundException("Directory does not exist.");

            if ( !(path.EndsWith("steamapps/") || path.EndsWith("steamapps")) )
                path = Path.Combine(path, "steamapps");

            return path;
        }

        public bool IsSteam(){ return _isSteam; }
        public override string ToString() { return _path; }
    }
}