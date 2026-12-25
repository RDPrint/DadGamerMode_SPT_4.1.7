using System;
using BepInEx.Logging;
using Comfort.Common;
using RDPrint.DadGamerMode;
using EFT;
using UnityEngine;

namespace RDPrint.DadGamerMode.Features
{
    internal class NoFallingDamageComponent : MonoBehaviour
    {
        private Player player;

        protected static ManualLogSource Logger
        {
            get; private set;
        }

        private NoFallingDamageComponent()
        {
            if (Logger == null)
            {
                Logger = BepInEx.Logging.Logger.CreateLogSource("NoFallingDamageComponent");
            }
        }

        private void Start()
        {
            ResolvePlayer();
            dadGamerPlugin.NoFallingDamage.SettingChanged += OnNoFallingDamageChanged;
            Logger.LogDebug("DadGamerMode: Setting No Falling Damage");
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

        private void OnNoFallingDamageChanged(object sender, EventArgs e)
        {
            if (!dadGamerPlugin.NoFallingDamage.Value && ResolvePlayer() && player.MovementContext != null)
            {
                // Restore EFT's dynamic weight-based FallSafeHeight instead of hardcoding 1.8m
                player.MovementContext.WeightRelatedValuesUpdated();
            }
        }

        private void Update()
        {
            if (PauseComponent.IsPaused)
            {
                return;
            }

            if (!ResolvePlayer() || player.ActiveHealthController == null)
            {
                return;
            }

            if (dadGamerPlugin.NoFallingDamage.Value)
            {
                player.ActiveHealthController.FallSafeHeight = 999999f;
            }
        }

        private void OnDestroy()
        {
            dadGamerPlugin.NoFallingDamage.SettingChanged -= OnNoFallingDamageChanged;
        }

        internal static void Enable()
        {
            if (Singleton<IBotGame>.Instantiated && Singleton<GameWorld>.Instance != null)
            {
                var gameWorld = Singleton<GameWorld>.Instance;
                gameWorld.GetOrAddComponent<NoFallingDamageComponent>();
            }
        }
    }
}
