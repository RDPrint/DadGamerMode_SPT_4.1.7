using System;
using BepInEx.Logging;
using Comfort.Common;
using RDPrint.DadGamerMode;
using EFT;
using UnityEngine;

namespace RDPrint.DadGamerMode.Features
{
    internal class HydrationComponent : MonoBehaviour
    {
        private Player player;

        protected static ManualLogSource Logger
        {
            get; private set;
        }

        private HydrationComponent()
        {
            if (Logger == null)
            {
                Logger = BepInEx.Logging.Logger.CreateLogSource("HydrationComponent");
            }
        }

        private void Start()
        {
            player = Singleton<GameWorld>.Instance.MainPlayer;
            if (player != null && player.ActiveHealthController != null)
            {
                //setup event so it doesn't have to check every frame
                player.ActiveHealthController.HydrationChangedEvent += ActiveHealthController_HydrationChangedEvent;
            }
        }

        private void ActiveHealthController_HydrationChangedEvent(float obj)
        {
            if (dadGamerPlugin.MaxHydrationToggle.Value && player != null && player.ActiveHealthController != null)
            {
                player.ActiveHealthController.ChangeHydration(player.ActiveHealthController.Hydration.Maximum);
            }
        }

        private void OnDestroy()
        {
            if (player != null && player.ActiveHealthController != null)
            {
                player.ActiveHealthController.HydrationChangedEvent -= ActiveHealthController_HydrationChangedEvent;
            }
        }

        public static void Enable()
        {
            if (Singleton<IBotGame>.Instantiated)
            {
                var gameWorld = Singleton<GameWorld>.Instance;
                gameWorld.GetOrAddComponent<HydrationComponent>();

                Logger.LogDebug("DadGamerMode: Setting Max Hydration");
            }
        }
    }
}
