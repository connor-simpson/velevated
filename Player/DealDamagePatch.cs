using HarmonyLib;
using ProjectM;
using ProjectM.Gameplay.Systems;
using System;
using Unity.Collections;

namespace VElevated.Player

{


    [HarmonyPatch]
    internal static class DealDamageSystemPatch
    {

        [HarmonyPatch(typeof(CreateGameplayEventsOnDamageTakenSystem), nameof(CreateGameplayEventsOnDamageTakenSystem.OnUpdate))]
        [HarmonyPostfix]
        private static void Postfix()
        {

            //Core.Logger.LogDebug($"DealDamageSystem.OnUpdate");
            try
            {
                //var damageTakenEvent = __instance._Query.ToComponentDataArray<DealDamageEvent>(Allocator.Temp);
                PlayerEvents.OnPlayerDamage();
                
            }
            catch (Exception e)
            {

               // PlayerEvents.OnPlayerDamage("Nope");

            }
        }
    }
}