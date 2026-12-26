using System;
using BepInEx.Logging;
using Comfort.Common;
using EFT;
using EFT.CameraControl;
using EFT.InventoryLogic;
using UnityEngine;

namespace RDPrint.DadGamerMode.Features
{
    internal enum PredatorVisionMode
    {
        Normal = 0,
        WhiteHot = 1,
        BlackHot = 2,
        Fusion = 3,
        Rainbow = 4,
        GreenNvg = 5,
        WhitePhosphorNvg = 6
    }

    internal class PredatorVisionComponent : MonoBehaviour
    {
        private const int ModeCount = 7;
        private const float FullScreenMaskSize = 100f;
        private const float ToastDurationSeconds = 2f;

        private string _toastText = string.Empty;
        private float _toastUntil;
        private GUIStyle _toastTextStyle;

        private bool _savedThermalDefaults;
        private ThermalVisionComponent.SelectablePalette _origPalette;
        private float _origDepthFade;
        private float _origMainCoef;
        private float _origMinTemp;
        private float _origRampShift;
        private Texture _origTvMask;
        private float _origTvMaskSize;
        private bool _origIsNoisy;
        private bool _origIsFpsStuck;
        private bool _origIsGlitch;
        private bool _origIsMotionBlurred;
        private bool _origIsPixelated;

        private bool _savedNvgDefaults;
        private float _origNvIntensity;
        private float _origNvNoiseInt;
        private float _origNvNoiseScale;
        private Texture _origNvMask;
        private float _origNvMaskSize;
        private Color _origNvColor;

        internal static PredatorVisionMode CurrentMode { get; private set; } = PredatorVisionMode.Normal;
        internal static bool IsCustomVisionActive => CurrentMode != PredatorVisionMode.Normal;

        private static ManualLogSource Logger => dadGamerPlugin.Logger;

        internal static void Enable()
        {
            if (Singleton<IBotGame>.Instantiated && Singleton<GameWorld>.Instance != null)
            {
                GameWorld gameWorld = Singleton<GameWorld>.Instance;
                gameWorld.GetOrAddComponent<PredatorVisionComponent>();
                Logger?.LogDebug("DadGamerMode: PredatorVisionComponent enabled");
            }
        }

        private void Start()
        {
            CurrentMode = PredatorVisionMode.Normal;
            dadGamerPlugin.PredatorModeEnabled.SettingChanged += OnPredatorSettingChanged;
        }

        private void OnPredatorSettingChanged(object sender, EventArgs e)
        {
            if (!dadGamerPlugin.PredatorModeEnabled.Value && CurrentMode != PredatorVisionMode.Normal)
            {
                ApplyMode(PredatorVisionMode.Normal, showToast: false, restoreGearVision: true);
            }
        }

        private void Update()
        {
            if (!dadGamerPlugin.PredatorModeEnabled.Value)
            {
                if (CurrentMode != PredatorVisionMode.Normal)
                {
                    ApplyMode(PredatorVisionMode.Normal, showToast: false, restoreGearVision: true);
                }
                return;
            }

            if (PauseComponent.IsPaused || !Singleton<GameWorld>.Instantiated || Singleton<GameWorld>.Instance == null)
            {
                return;
            }

            // Avoid cycling vision while typing in F12 Configuration Manager search, tags, console, or chat
            if (Cursor.lockState != CursorLockMode.Locked || GUIUtility.keyboardControl != 0)
            {
                return;
            }

            if (dadGamerPlugin.PredatorModeHotkey.Value.IsDown())
            {
                PredatorVisionMode next = (PredatorVisionMode)(((int)CurrentMode + 1) % ModeCount);
                ApplyMode(next, showToast: true, restoreGearVision: next == PredatorVisionMode.Normal);
            }
        }

        private void ApplyMode(PredatorVisionMode mode, bool showToast, bool restoreGearVision)
        {
            if (!CameraManager.Exist || CameraManager.Instance == null)
            {
                CurrentMode = PredatorVisionMode.Normal;
                return;
            }

            CameraManager camMgr = CameraManager.Instance;
            CurrentMode = mode;

            try
            {
                switch (mode)
                {
                    case PredatorVisionMode.Normal:
                        SetThermalEnabled(camMgr.ThermalVision, false);
                        SetNightVisionEnabled(camMgr.NightVision, false);
                        RestoreOriginalDefaults(camMgr);
                        if (restoreGearVision)
                        {
                            RestoreEquippedHeadgearVision();
                        }
                        break;

                    case PredatorVisionMode.WhiteHot:
                        ApplyThermalPalette(camMgr, ThermalVisionComponent.SelectablePalette.WhiteHot);
                        break;

                    case PredatorVisionMode.BlackHot:
                        ApplyThermalPalette(camMgr, ThermalVisionComponent.SelectablePalette.BlackHot);
                        break;

                    case PredatorVisionMode.Fusion:
                        ApplyThermalPalette(camMgr, ThermalVisionComponent.SelectablePalette.Fusion);
                        break;

                    case PredatorVisionMode.Rainbow:
                        ApplyThermalPalette(camMgr, ThermalVisionComponent.SelectablePalette.Rainbow);
                        break;

                    case PredatorVisionMode.GreenNvg:
                        ApplyNightVisionPreset(camMgr, new Color32(99, 255, 86, 254), 2.4f);
                        break;

                    case PredatorVisionMode.WhitePhosphorNvg:
                        ApplyNightVisionPreset(camMgr, new Color32(190, 235, 255, 254), 2.35f);
                        break;
                }

                if (showToast && dadGamerPlugin.PredatorModeBanner.Value)
                {
                    _toastText = $"VISION: {GetDisplayName(mode)}";
                    _toastUntil = Time.realtimeSinceStartup + ToastDurationSeconds;
                }
            }
            catch (Exception e)
            {
                Logger?.LogError(e);
            }
        }

        private static void SetThermalEnabled(ThermalVision tv, bool enabled)
        {
            if (tv == null)
            {
                return;
            }

            tv.StartSwitch(enabled);
            tv.FastForwardSwitch();
        }

        private static void SetNightVisionEnabled(BSG.CameraEffects.NightVision nv, bool enabled)
        {
            if (nv == null)
            {
                return;
            }

            nv.StartSwitch(enabled);
            nv.FastForwardSwitch();
        }

        private void ApplyThermalPalette(CameraManager camMgr, ThermalVisionComponent.SelectablePalette palette)
        {
            SetNightVisionEnabled(camMgr.NightVision, false);

            ThermalVision tv = camMgr.ThermalVision;
            if (tv == null)
            {
                return;
            }

            if (!_savedThermalDefaults && tv.ThermalVisionUtilities != null)
            {
                _savedThermalDefaults = true;
                _origPalette = tv.ThermalVisionUtilities.CurrentRampPalette;
                _origDepthFade = tv.ThermalVisionUtilities.DepthFade;
                if (tv.ThermalVisionUtilities.ValuesCoefs != null)
                {
                    _origMainCoef = tv.ThermalVisionUtilities.ValuesCoefs.MainTexColorCoef;
                    _origMinTemp = tv.ThermalVisionUtilities.ValuesCoefs.MinimumTemperatureValue;
                    _origRampShift = tv.ThermalVisionUtilities.ValuesCoefs.RampShift;
                }
                if (tv.ThermalVisionUtilities.MaskDescription != null)
                {
                    _origTvMask = tv.ThermalVisionUtilities.MaskDescription.Mask;
                    _origTvMaskSize = tv.ThermalVisionUtilities.MaskDescription.MaskSize;
                }
                _origIsNoisy = tv.IsNoisy;
                _origIsFpsStuck = tv.IsFpsStuck;
                _origIsGlitch = tv.IsGlitch;
                _origIsMotionBlurred = tv.IsMotionBlurred;
                _origIsPixelated = tv.IsPixelated;
            }

            if (tv.ThermalVisionUtilities != null)
            {
                tv.ThermalVisionUtilities.CurrentRampPalette = palette;
                tv.ThermalVisionUtilities.DepthFade = 0.03f;
                if (tv.ThermalVisionUtilities.ValuesCoefs != null)
                {
                    tv.ThermalVisionUtilities.ValuesCoefs.MainTexColorCoef = 0.2f;
                    tv.ThermalVisionUtilities.ValuesCoefs.MinimumTemperatureValue = 0.25f;
                    tv.ThermalVisionUtilities.ValuesCoefs.RampShift = -0.059f;
                }
                if (tv.ThermalVisionUtilities.MaskDescription != null)
                {
                    tv.ThermalVisionUtilities.MaskDescription.Mask = null;
                    tv.ThermalVisionUtilities.MaskDescription.MaskSize = FullScreenMaskSize;
                }
            }

            tv.IsNoisy = false;
            tv.IsFpsStuck = false;
            tv.IsGlitch = false;
            tv.IsMotionBlurred = false;
            tv.IsPixelated = false;

            tv.StartSwitch(true);
            tv.FastForwardSwitch();
            tv.SetMaterialProperties();
        }

        private void ApplyNightVisionPreset(CameraManager camMgr, Color32 color, float intensity)
        {
            SetThermalEnabled(camMgr.ThermalVision, false);

            BSG.CameraEffects.NightVision nv = camMgr.NightVision;
            if (nv == null)
            {
                return;
            }

            if (!_savedNvgDefaults)
            {
                _savedNvgDefaults = true;
                _origNvIntensity = nv.Intensity;
                _origNvNoiseInt = nv.NoiseIntensity;
                _origNvNoiseScale = nv.NoiseScale;
                _origNvMask = nv.Mask;
                _origNvMaskSize = nv.MaskSize;
                _origNvColor = nv.Color;
            }

            nv.Intensity = intensity;
            nv.NoiseIntensity = 0f;
            nv.NoiseScale = 5f;
            nv.Mask = null;
            nv.MaskSize = FullScreenMaskSize;
            nv.Color = color;

            nv.StartSwitch(true);
            nv.FastForwardSwitch();
            nv.ApplySettings();
        }

        private void RestoreOriginalDefaults(CameraManager camMgr)
        {
            if (_savedThermalDefaults && camMgr.ThermalVision != null)
            {
                ThermalVision tv = camMgr.ThermalVision;
                if (tv.ThermalVisionUtilities != null)
                {
                    tv.ThermalVisionUtilities.CurrentRampPalette = _origPalette;
                    tv.ThermalVisionUtilities.DepthFade = _origDepthFade;
                    if (tv.ThermalVisionUtilities.ValuesCoefs != null)
                    {
                        tv.ThermalVisionUtilities.ValuesCoefs.MainTexColorCoef = _origMainCoef;
                        tv.ThermalVisionUtilities.ValuesCoefs.MinimumTemperatureValue = _origMinTemp;
                        tv.ThermalVisionUtilities.ValuesCoefs.RampShift = _origRampShift;
                    }
                    if (tv.ThermalVisionUtilities.MaskDescription != null)
                    {
                        tv.ThermalVisionUtilities.MaskDescription.Mask = _origTvMask;
                        tv.ThermalVisionUtilities.MaskDescription.MaskSize = _origTvMaskSize;
                    }
                }
                tv.IsNoisy = _origIsNoisy;
                tv.IsFpsStuck = _origIsFpsStuck;
                tv.IsGlitch = _origIsGlitch;
                tv.IsMotionBlurred = _origIsMotionBlurred;
                tv.IsPixelated = _origIsPixelated;
                tv.SetMaterialProperties();
            }

            if (_savedNvgDefaults && camMgr.NightVision != null)
            {
                BSG.CameraEffects.NightVision nv = camMgr.NightVision;
                nv.Intensity = _origNvIntensity;
                nv.NoiseIntensity = _origNvNoiseInt;
                nv.NoiseScale = _origNvNoiseScale;
                nv.Mask = _origNvMask;
                nv.MaskSize = _origNvMaskSize;
                nv.Color = _origNvColor;
                nv.ApplySettings();
            }
        }

        private static void RestoreEquippedHeadgearVision()
        {
            try
            {
                PlayerCameraController pcc = UnityEngine.Object.FindObjectOfType<PlayerCameraController>();
                if (pcc != null && pcc.Player != null && pcc.Player.IsYourPlayer)
                {
                    pcc.method_5();
                    pcc.method_4();
                }
            }
            catch (Exception e)
            {
                Logger?.LogError(e);
            }
        }

        private static string GetDisplayName(PredatorVisionMode mode)
        {
            switch (mode)
            {
                case PredatorVisionMode.WhiteHot:
                    return "WHITE HOT THERMAL";
                case PredatorVisionMode.BlackHot:
                    return "BLACK HOT THERMAL";
                case PredatorVisionMode.Fusion:
                    return "FUSION THERMAL";
                case PredatorVisionMode.Rainbow:
                    return "RAINBOW THERMAL";
                case PredatorVisionMode.GreenNvg:
                    return "GREEN NIGHT VISION";
                case PredatorVisionMode.WhitePhosphorNvg:
                    return "WHITE PHOSPHOR NVG";
                default:
                    return "NORMAL";
            }
        }

        private void OnGUI()
        {
            if (string.IsNullOrEmpty(_toastText) || Time.realtimeSinceStartup > _toastUntil || !dadGamerPlugin.PredatorModeBanner.Value)
            {
                return;
            }

            EnsureStyles();

            const float width = 280f;
            const float height = 34f;
            float x = (Screen.width - width) * 0.5f;
            float y = 26f;

            GUI.Box(new Rect(x, y, width, height), string.Empty, GUI.skin.box);
            GUI.Label(new Rect(x, y, width, height), _toastText, _toastTextStyle);
        }

        private void EnsureStyles()
        {
            if (_toastTextStyle == null)
            {
                _toastTextStyle = new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.MiddleCenter,
                    fontSize = 15,
                    fontStyle = FontStyle.Bold
                };
                _toastTextStyle.normal.textColor = new Color(0.95f, 0.90f, 0.55f, 1f);
            }
        }

        private void OnDestroy()
        {
            dadGamerPlugin.PredatorModeEnabled.SettingChanged -= OnPredatorSettingChanged;
            try
            {
                if (CurrentMode != PredatorVisionMode.Normal && CameraManager.Exist && CameraManager.Instance != null)
                {
                    ApplyMode(PredatorVisionMode.Normal, showToast: false, restoreGearVision: false);
                }
            }
            catch
            {
                // Ignore teardown race when camera effects are already destroyed during raid exit.
            }
            CurrentMode = PredatorVisionMode.Normal;
        }
    }
}
