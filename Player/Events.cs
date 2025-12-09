using Bloody.Core.GameData.v1;
using ProjectM;
using ProjectM.Gameplay.Systems;
using Unity.Entities;
using Unity.Collections;
using Bloody.Core.Methods;
using BepInEx.Logging;
using Bloody.Core.API.v1;
using Bloody.Core.Helper.v1;

namespace VElevated.Player
{
    internal class PlayerEvents
    {

        ManualLogSource Log;

        public static void Listen()
        {
            // Subscribe to player join event
            // Example: PlayerManager.OnPlayerJoin += OnPlayerJoin;
            //Log.LogInfo("Listening to player damage events.");
          
            //EventsHandlerSystem.OnDamage += OnPlayerDamage;
            EventsHandlerSystem.OnDeath += OnPlayerDeath;
            
        }
        
        public static void Unlisten()
        {

            //EventsHandlerSystem.OnDamage -= OnPlayerDamage;
            EventsHandlerSystem.OnDeath -= OnPlayerDeath;
        }

        private static void OnPlayerDeath(DeathEventListenerSystem sender, NativeArray<DeathEvent> deathEvents)
        {
            foreach (var user in GameData.Users.Online)
            {
                user.SendSystemMessage("Death event detected!");
            }
        }

        public static void OnPlayerDamage()
        {

            foreach(var user in GameData.Users.Online)
            {

                if (user.IsAdmin)
                {
                    BuffSystem.BuffPlayer(user.Character.Entity, user.Entity, Prefabs.AB_Cursed_Witch_CorruptedGhouls_Summon, -1);
          
                }
            }

        }

    }
}