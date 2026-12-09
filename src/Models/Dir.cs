namespace Legion.Models 
{
    public class Dir {
        private bool _isSteam;
        public bool IsSteam {get {return _isSteam;}}
        public string Path;
        
        ///<summary>
        /// If a steam directory shall be added, ´path´ must be the path of '.../Steam/' directory.
        ///</summary>
        public Dir(string path, bool isSteam = false) {
            Path = path;
            if ( !(path.EndsWith("/steamapps") || path.EndsWith("/steamapps/")) )
                Path = $"{path}/steamapps";
            
            _isSteam = isSteam;
        }
    }
}