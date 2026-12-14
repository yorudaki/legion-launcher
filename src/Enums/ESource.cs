using System.ComponentModel;
using System.Security.Cryptography;
using Legion.Models;
using Legion.Services;
namespace Legion.Enums
{
    public enum ESource {
        Exe,
        Steam,
        AppImage
    }

    public static class Extension
    {
        public static void LaunchGame(this ESource source, string path, int id)
        {
            switch (source)
            {
                case ESource.Exe:
                    GameServices.StartGame(path);
                break;

                case ESource.Steam:
                    SteamServices.StartGame(id);
                break;

                case ESource.AppImage:
                    GameServices.StartGame(path);
                break;
                
                default: break;
            }
        }
    }
}
