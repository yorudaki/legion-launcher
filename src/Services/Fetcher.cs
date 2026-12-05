using System;
using System.IO;
using System.Collections.Generic;

using Legion.Util;
using Legion.Models;
using Legion.Parsers;

namespace Legion.Services 
{
    public static class Fetcher {
        private static string[] FetchAcf(string dir = null) {
            string[] files = dir == null ? Directory.GetFiles(LegionPath.Steamapps, "*.acf") 
                                         : Directory.GetFiles($"{dir}/steamapps/", "*.acf");

            return files;
        }

        public static List<Game> GetSteamGames(string dir) {
            Game returnGame;
            var returnList = new List<Game>();
            string[] acfArray = FetchAcf(dir);

            foreach (string file in acfArray) {
                returnGame = AcfParser.GetGameFromAcf(file);
                
                if (returnGame != null)
                    returnList.Add(returnGame);
            }
            
            return returnList;
        }
    }
}