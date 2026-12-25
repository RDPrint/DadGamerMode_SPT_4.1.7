using System;
using BepInEx.Logging;
using Comfort.Common;
using RDPrint.DadGamerMode;
using EFT;
using EFT.HealthSystem;
using UnityEngine;

namespace RDPrint.DadGamerMode.Features
{
    internal class HydrationComponent : MonoBehaviour
    {
        private Player player;
        private ActiveHealthController _subscribedController;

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
            TrySubscribe();
        }

        private void Update()
        {
            if (_subscribedController == null)
            {
                TrySubscribe();
            }
        }

        private void TrySubscribe()
        {
            if (_subscribedController != null)
            {
                return;
            }

            if (player == null && Singleton<GameWorld>.Instantiated && Singleton<GameWorld>.Instance != null)
            {
                player = Singleton<GameWorld>.Instance.MainPlayer;
            }

            if (player != null && player.ActiveHealthController != null)
            {
                _subscribedController = player.ActiveHealthController;
                _subscribedController.HydrationChangedEvent += ActiveHealthController_HydrationChangedEvent;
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
            if (_subscribedController != null)
            {
                _subscribedController.HydrationChangedEvent -= ActiveHealthController_HydrationChangedEvent;
            }

            _subscribedController = null;
            player = null;
        }

        public static void Enable()
        {
            if (Singleton<IBotGame>.Instantiated && Singleton<GameWorld>.Instance != null)
            {
                var gameWorld = Singleton<GameWorld>.Instance;
                gameWorld.GetOrAddComponent<HydrationComponent>();

                Logger.LogDebug("DadGamerMode: Setting Max Hydration");
            }
        }
    }
}
