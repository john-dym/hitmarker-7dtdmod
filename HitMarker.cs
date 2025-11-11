using HarmonyLib;
using System.Reflection;



namespace HitMarker
{
    public class HitMarkerInit : IModApi
    {
        public void InitMod(Mod _modInstance)
        {
            var harmony = new Harmony("com.mutedfury.hitmarker");
            harmony.PatchAll(Assembly.GetExecutingAssembly());
        }
    }
}