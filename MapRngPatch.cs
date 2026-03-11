using HarmonyLib;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.Runs;
using System.Linq;

namespace MyMapMod.Patches;


[HarmonyPatch(typeof(StandardActMap), MethodType.Constructor)]

[HarmonyPatch(new[] { typeof(Rng), typeof(MegaCrit.Sts2.Core.Models.ActModel), typeof(bool), typeof(bool), typeof(bool), typeof(MapPointTypeCounts), typeof(bool) })]
public static class MapRngPatch
{
 
    public static void Prefix(ref Rng mapRng)
    {
        
        if (MapSwitcher.MapRerollOffset > 0)
        {
   
            mapRng.FastForwardCounter(MapSwitcher.MapRerollOffset * 100);
        }
    }
}