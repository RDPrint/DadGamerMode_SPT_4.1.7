using System;
using BepInEx.Logging;
using Comfort.Common;
using RDPrint.DadGamerMode;
using EFT;
using UnityEngine;

namespace RDPrint.DadGamerMode.Features
{
    internal class EnergyComponent : MonoBehaviour
    {
        private Player player;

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
            player = Singleton<GameWorld>.Instance.MainPlayer;
            if (player != null && player.ActiveHealthController != null)
            {
                player.ActiveHealthController.EnergyChangedEvent += ActiveHealthController_EnergyChangedEvent;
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
            if (player != null && player.ActiveHealthController != null)
            {
                player.ActiveHealthController.EnergyChangedEvent -= ActiveHealthController_EnergyChangedEvent;
            }
        }

        public static void Enable()
        {
            if (Singleton<IBotGame>.Instantiated)
            {
                var gameWorld = Singleton<GameWorld>.Instance;
                gameWorld.GetOrAddComponent<EnergyComponent>();

                Logger.LogDebug("DadGamerMode: Setting Energy Component");
            }
        }
    }
}
