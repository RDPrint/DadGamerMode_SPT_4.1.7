using System;
using BepInEx.Logging;
using Comfort.Common;
using RDPrint.DadGamerMode;
using EFT;
using UnityEngine;

namespace RDPrint.DadGamerMode.Features
{
    internal class MagReloadSpeed : MonoBehaviour
    {
        private float defaultBaseLoadTime = 0.85f;
        private float defaultBaseUnloadTime = 0.3f;

        protected static ManualLogSource Logger
        {
            get; private set;
        }

        private MagReloadSpeed()
        {
            if (Logger == null)
            {
                Logger = BepInEx.Logging.Logger.CreateLogSource("MagReloadSpeed");
            }
        }

        private void Start()
        {
            if (Singleton<GlobalConfiguration>.Instantiated)
            {
                defaultBaseLoadTime = Singleton<GlobalConfiguration>.Instance.BaseLoadTime;
                defaultBaseUnloadTime = Singleton<GlobalConfiguration>.Instance.BaseUnloadTime;
            }

            // Subscribe to configuration change events
            dadGamerPlugin.ReloadSpeed.SettingChanged += OnReloadSpeedChanged;
            dadGamerPlugin.UnloadSpeed.SettingChanged += OnUnloadSpeedChanged;
            dadGamerPlugin.ToggleReloadUnloadSpeed.SettingChanged += OnToggleReloadUnloadSpeedChanged;

            if (dadGamerPlugin.ToggleReloadUnloadSpeed.Value && Singleton<GlobalConfiguration>.Instantiated)
            {
                Singleton<GlobalConfiguration>.Instance.BaseLoadTime = dadGamerPlugin.ReloadSpeed.Value;
                Singleton<GlobalConfiguration>.Instance.BaseUnloadTime = dadGamerPlugin.UnloadSpeed.Value;
            }
        }

        private void OnReloadSpeedChanged(object sender, EventArgs e)
        {
            if (dadGamerPlugin.ToggleReloadUnloadSpeed.Value && Singleton<GlobalConfiguration>.Instantiated)
            {
                Singleton<GlobalConfiguration>.Instance.BaseLoadTime = dadGamerPlugin.ReloadSpeed.Value;
            }
        }

        private void OnUnloadSpeedChanged(object sender, EventArgs e)
        {
            if (dadGamerPlugin.ToggleReloadUnloadSpeed.Value && Singleton<GlobalConfiguration>.Instantiated)
            {
                Singleton<GlobalConfiguration>.Instance.BaseUnloadTime = dadGamerPlugin.UnloadSpeed.Value;
            }
        }

        private void OnToggleReloadUnloadSpeedChanged(object sender, EventArgs e)
        {
            if (!Singleton<GlobalConfiguration>.Instantiated)
            {
                return;
            }

            if (dadGamerPlugin.ToggleReloadUnloadSpeed.Value)
            {
                Singleton<GlobalConfiguration>.Instance.BaseLoadTime = dadGamerPlugin.ReloadSpeed.Value;
                Singleton<GlobalConfiguration>.Instance.BaseUnloadTime = dadGamerPlugin.UnloadSpeed.Value;
            }
            else
            {
                // Restore original engine defaults without overwriting saved user config values
                Singleton<GlobalConfiguration>.Instance.BaseLoadTime = defaultBaseLoadTime;
                Singleton<GlobalConfiguration>.Instance.BaseUnloadTime = defaultBaseUnloadTime;
            }
        }

        public static void Enable()
        {
            if (Singleton<IBotGame>.Instantiated)
            {
                var gameWorld = Singleton<GameWorld>.Instance;
                gameWorld.GetOrAddComponent<MagReloadSpeed>();
            }
        }

        private void OnDestroy()
        {
            if (Singleton<GlobalConfiguration>.Instantiated)
            {
                Singleton<GlobalConfiguration>.Instance.BaseLoadTime = defaultBaseLoadTime;
                Singleton<GlobalConfiguration>.Instance.BaseUnloadTime = defaultBaseUnloadTime;
            }

            // Unsubscribe from configuration change events
            dadGamerPlugin.ReloadSpeed.SettingChanged -= OnReloadSpeedChanged;
            dadGamerPlugin.UnloadSpeed.SettingChanged -= OnUnloadSpeedChanged;
            dadGamerPlugin.ToggleReloadUnloadSpeed.SettingChanged -= OnToggleReloadUnloadSpeedChanged;
        }
    }
}
