using System.Collections.Generic;
using Status_Effect.EffectStats;
using UnityEngine;

//https://en.wikipedia.org/wiki/Lazy_initialization#C#
// if loading this results in getting lag when constantly loading new effects
// try and load them all in when the game starts and insert them inside the dictionary.
// make a getter function afterwards.

namespace Status_Effect
{
    public static class StatEffectLoader
    {
        private const string FILE_PATH = "Status Effect Stats/"; 
        private static Dictionary<string, BaseStatusEffectStats> stats = new();

        public static T GetStats<T>(string name) where T: BaseStatusEffectStats // get specific status effect stats based on T 
        {
            if (stats.TryGetValue(name, out var effect)) return (T)effect; // returns effect if it already exists inside the dictionary
            var newEffect = Resources.Load<T>(FILE_PATH + name); // load effect if it wasn't already inside the dictionary
            stats.Add(name, newEffect); // add effect inside the dictionary
            return (T)newEffect; // return newly loaded effect
        }
    }
}