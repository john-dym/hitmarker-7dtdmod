using HarmonyLib;

namespace HitMarker
{
    [HarmonyPatch(typeof(EntityAlive))]
    [HarmonyPatch("DamageEntity")]
    public class EntityAlive_DamageEntity_Patch
    {
        static void Prefix(EntityAlive __instance, out bool __state)
        {
            // Store if the entity was alive BEFORE taking damage
            __state = __instance.IsAlive();
        }
        
        static void Postfix(EntityAlive __instance, DamageSource _damageSource, int _strength, bool _criticalHit, float _impulseScale, bool __state)
        {
            // Only proceed if entity was alive before damage
            if (!__state)
                return;
            
            // Check if damage was dealt by the local player
            if (_damageSource.getEntityId() != -1)
            {
                Entity sourceEntity = GameManager.Instance.World.GetEntity(_damageSource.getEntityId());
                
                if (sourceEntity != null && sourceEntity is EntityPlayerLocal)
                {
                    bool isKill = __instance.IsDead();
                    
                    if (isKill)
                    {
                        HitMarkerUI.Instance.ShowKillMarker(_criticalHit);
                    }
                    else
                    {
                        HitMarkerUI.Instance.ShowHitMarker(_criticalHit);
                    }
                }
            }
        }
    }
}