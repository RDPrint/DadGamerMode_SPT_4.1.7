using BepInEx.Logging;
using Comfort.Common;
using RDPrint.DadGamerMode;
using EFT;
using UnityEngine;

namespace RDPrint.DadGamerMode.Features
{
    internal class MaxStaminaComponent : MonoBehaviour
    {
        private Player player;

        protected static ManualLogSource Logger
        {
            get; private set;
        }

        private MaxStaminaComponent()
        {
            if (Logger == null)
            {
                Logger = BepInEx.Logging.Logger.CreateLogSource("MaxStaminaComponent");
            }
        }

        private void Start()
        {
            ResolvePlayer();
        }

        private bool ResolvePlayer()
        {
            if (player != null)
            {
                return true;
            }

            if (Singleton<GameWorld>.Instantiated && Singleton<GameWorld>.Instance != null)
            {
                player = Singleton<GameWorld>.Instance.MainPlayer;
            }

            return player != null;
        }

        private void Update()
        {
            if (PauseComponent.IsPaused)
            {
                return;
            }

            if (!ResolvePlayer() || player.Physical == null)
            {
                return;
            }

            if (dadGamerPlugin.MaxStaminaToggle.Value)
            {
                player.Physical.Stamina.Current = player.Physical.Stamina.TotalCapacity.Value;
                player.Physical.HandsStamina.Current = player.Physical.HandsStamina.TotalCapacity.Value;
                player.Physical.Oxygen.Current = player.Physical.Oxygen.TotalCapacity.Value;
            }
        }

        public static void Enable()
        {
            if (Singleton<IBotGame>.Instantiated && Singleton<GameWorld>.Instance != null)
            {
                var gameWorld = Singleton<GameWorld>.Instance;
                gameWorld.GetOrAddComponent<MaxStaminaComponent>();

                Logger.LogDebug("DadGamerMode: Setting Max Stamina");
            }
        }
    }
}
