using System;
using BepInEx.Logging;
using Comfort.Common;
using RDPrint.DadGamerMode;
using EFT;
using EFT.HealthSystem;
using UnityEngine;

namespace RDPrint.DadGamerMode.Features
{
    internal class EnergyComponent : MonoBehaviour
    {
        private Player player;
        private ActiveHealthController _subscribedController;

        protected static ManualLogSource Logger
        {
            get; private set;
        }

        private EnergyComponent()
        {
            if (Logger == null)
            {
                Logger = BepInEx.Logging.Logger.CreateLogSource("EnergyComponent");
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
                _subscribedController.EnergyChangedEvent += ActiveHealthController_EnergyChangedEvent;
            }
        }

        private void ActiveHealthController_EnergyChangedEvent(float obj)
        {
            if (dadGamerPlugin.MaxEnergyToggle.Value && player != null && player.ActiveHealthController != null)
            {
                player.ActiveHealthController.ChangeEnergy(player.ActiveHealthController.Energy.Maximum);
            }
        }

        private void OnDestroy()
        {
            if (_subscribedController != null)
            {
                _subscribedController.EnergyChangedEvent -= ActiveHealthController_EnergyChangedEvent;
            }

            _subscribedController = null;
            player = null;
        }

        public static void Enable()
        {
            if (Singleton<IBotGame>.Instantiated && Singleton<GameWorld>.Instance != null)
            {
                var gameWorld = Singleton<GameWorld>.Instance;
                gameWorld.GetOrAddComponent<EnergyComponent>();

                Logger.LogDebug("DadGamerMode: Setting Energy Component");
            }
        }
    }
}
