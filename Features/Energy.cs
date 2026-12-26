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
        private bool _isRestoring;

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
            if (_isRestoring || !dadGamerPlugin.MaxEnergyToggle.Value || player == null)
            {
                return;
            }

            ActiveHealthController hc = player.ActiveHealthController;
            if (hc == null || hc.Energy.Current >= hc.Energy.Maximum)
            {
                return;
            }

            try
            {
                _isRestoring = true;
                hc.ChangeEnergy(hc.Energy.Maximum);
            }
            finally
            {
                _isRestoring = false;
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
