using BepInEx.Logging;
using Comfort.Common;
using RDPrint.DadGamerMode;
using EFT;
using EFT.Ballistics;
using EFT.HealthSystem;
using UnityEngine;

namespace RDPrint.DadGamerMode.Features
{
    internal class CODModeComponent : MonoBehaviour
    {
        private const float HealInterval = 1f;
        private const float CleanupInterval = 0.25f;

        private Player player;
        private ActiveHealthController healthController;
        private float timeSinceLastHit;
        private float timeSinceLastHeal;
        private float _cleanupTimer;
        private bool isRegenerating;
        private bool _subscribed;
        private bool _needsEffectCleanup;
        private GUIStyle _secondChanceTextStyle;

        private static readonly EBodyPart[] bodyPartsDict =
        {
            EBodyPart.Stomach,
            EBodyPart.Chest,
            EBodyPart.Head,
            EBodyPart.RightLeg,
            EBodyPart.LeftLeg,
            EBodyPart.LeftArm,
            EBodyPart.RightArm
        };

        protected static ManualLogSource Logger
        {
            get; private set;
        }

        private CODModeComponent()
        {
            if (Logger == null)
            {
                Logger = BepInEx.Logging.Logger.CreateLogSource("CODModeComponent");
            }
        }

        internal static void Enable()
        {
            if (Singleton<IBotGame>.Instantiated)
            {
                var gameWorld = Singleton<GameWorld>.Instance;
                gameWorld.GetOrAddComponent<CODModeComponent>();

                Logger.LogDebug("DadGamerMode: CODModeComponent enabled");
            }
        }

        private void Start()
        {
            isRegenerating = false;
            timeSinceLastHit = 0f;
            timeSinceLastHeal = 0f;
            _cleanupTimer = CleanupInterval;
            _needsEffectCleanup = true;
            TryInitialize();
        }

        private bool TryInitialize()
        {
            if (_subscribed && player != null && healthController != null)
            {
                return true;
            }

            if (player == null && Singleton<GameWorld>.Instantiated && Singleton<GameWorld>.Instance != null)
            {
                player = Singleton<GameWorld>.Instance.MainPlayer;
            }

            if (healthController == null && player != null)
            {
                healthController = player.ActiveHealthController;
            }

            if (!_subscribed && player != null && healthController != null)
            {
                player.OnPlayerDeadOrUnspawn += Player_OnPlayerDeadOrUnspawn;
                player.BeingHitAction += Player_BeingHitAction;
                healthController.EffectAddedEvent += HealthController_EffectAddedEvent;
                _subscribed = true;
            }

            return player != null && healthController != null;
        }

        private static bool IsRemovableCODEffect(ActiveHealthController.Effect effectObj)
        {
            if (effectObj == null)
            {
                return false;
            }

            if (dadGamerPlugin.CODAutoHealBleeds.Value && effectObj is ActiveHealthController.Bleeding)
            {
                return true;
            }

            if (dadGamerPlugin.CODAutoHealBrokenLimbs.Value && effectObj is ActiveHealthController.Fracture)
            {
                return true;
            }

            if (!dadGamerPlugin.CODBleedingDamageToggle.Value || dadGamerPlugin.CODAutoHealBrokenLimbs.Value)
            {
                if (effectObj is ActiveHealthController.Pain
                    || effectObj is ActiveHealthController.Tremor)
                {
                    return true;
                }
            }

            return false;
        }

        private void RemoveEffectCleanly(ActiveHealthController.Effect effectObj)
        {
            if (effectObj == null || healthController == null)
            {
                return;
            }

            if (effectObj.Existing)
            {
                effectObj.ForceRemove();
            }
            else
            {
                healthController.RemoveEffectFromList(effectObj);
            }
        }

        private void ClearStatusDebuffs()
        {
            if (healthController == null)
            {
                return;
            }

            bool healBleeds = dadGamerPlugin.CODAutoHealBleeds.Value;
            bool healBrokenLimbs = dadGamerPlugin.CODAutoHealBrokenLimbs.Value;
            bool clearPainTremor = !dadGamerPlugin.CODBleedingDamageToggle.Value;

            if (healBleeds || healBrokenLimbs || clearPainTremor)
            {
                var effects = healthController.Effects;
                if (effects != null)
                {
                    for (int i = effects.Count - 1; i >= 0; i--)
                    {
                        if (i >= effects.Count)
                        {
                            continue;
                        }

                        ActiveHealthController.Effect effectObj = effects[i];
                        if (IsRemovableCODEffect(effectObj))
                        {
                            RemoveEffectCleanly(effectObj);
                        }
                    }
                }
            }
        }

        private void RestoreDestroyedLimbs()
        {
            if (healthController == null || !dadGamerPlugin.CODAutoHealBrokenLimbs.Value || healthController.BodyState == null)
            {
                return;
            }

            foreach (var limb in bodyPartsDict)
            {
                if (limb == EBodyPart.Head || limb == EBodyPart.Chest)
                {
                    continue;
                }

                BaseHealthController<ActiveHealthController.Effect>.BodyPartState bodyPartState;
                if (healthController.BodyState.TryGetValue(limb, out bodyPartState)
                    && bodyPartState != null
                    && bodyPartState.IsDestroyed)
                {
                    healthController.RestoreBodyPart(limb, 1f);
                }
            }
        }

        private void HealthController_EffectAddedEvent(IHealthEffect effect)
        {
            if (effect == null || healthController == null)
            {
                return;
            }

            if (dadGamerPlugin.CODModeToggle.Value && !dadGamerPlugin.CODBleedingDamageToggle.Value)
            {
                ActiveHealthController.Effect effectObj = effect as ActiveHealthController.Effect;
                if (IsRemovableCODEffect(effectObj))
                {
                    // Defer removal to Update() so we do not re-enter Effect.NextState() mid-transition
                    _needsEffectCleanup = true;
                }
            }
        }

        private void Update()
        {
            if (PauseComponent.IsPaused)
            {
                return;
            }

            Patches.SecondChanceHelpers.Tick(Time.unscaledDeltaTime);

            if (!TryInitialize())
            {
                return;
            }

            if (dadGamerPlugin.CODModeToggle.Value)
            {
                if (!dadGamerPlugin.CODBleedingDamageToggle.Value)
                {
                    _cleanupTimer += Time.unscaledDeltaTime;
                    if (_needsEffectCleanup || _cleanupTimer >= CleanupInterval)
                    {
                        _needsEffectCleanup = false;
                        _cleanupTimer = 0f;
                        ClearStatusDebuffs();
                    }
                }

                timeSinceLastHit += Time.unscaledDeltaTime;

                if (timeSinceLastHit >= dadGamerPlugin.CODModeHealWait.Value)
                {
                    if (!isRegenerating)
                    {
                        isRegenerating = true;
                    }

                    timeSinceLastHeal += Time.unscaledDeltaTime;
                    if (timeSinceLastHeal >= HealInterval)
                    {
                        timeSinceLastHeal = 0f;
                        StartHealing();
                    }
                }
            }
        }

        private void StartHealing()
        {
            if (isRegenerating && dadGamerPlugin.CODModeToggle.Value && healthController != null && healthController.BodyState != null)
            {
                ClearStatusDebuffs();
                RestoreDestroyedLimbs();

                float healRate = dadGamerPlugin.CODModeHealRate.Value;

                foreach (var limb in bodyPartsDict)
                {
                    BaseHealthController<ActiveHealthController.Effect>.BodyPartState bodyPartState;
                    if (healthController.BodyState.TryGetValue(limb, out bodyPartState) && bodyPartState != null)
                    {
                        HealthValue currentHealth = bodyPartState.Health;
                        if (currentHealth != null && !currentHealth.AtMaximum && !bodyPartState.IsDestroyed)
                        {
                            float delta = Mathf.Min(healRate, currentHealth.Maximum - currentHealth.Current);
                            if (delta > 0f)
                            {
                                healthController.ChangeHealth(limb, delta, default(DamageInfo));
                            }
                        }
                    }
                }
            }
        }

        private void Disable()
        {
            if (_subscribed)
            {
                if (player != null)
                {
                    player.OnPlayerDeadOrUnspawn -= Player_OnPlayerDeadOrUnspawn;
                    player.BeingHitAction -= Player_BeingHitAction;
                }

                if (healthController != null)
                {
                    healthController.EffectAddedEvent -= HealthController_EffectAddedEvent;
                }

                _subscribed = false;
            }

            player = null;
            healthController = null;
        }

        private void OnGUI()
        {
            if (!Patches.SecondChanceHelpers.TryGetBanner(out string bannerText))
            {
                return;
            }

            if (_secondChanceTextStyle == null)
            {
                _secondChanceTextStyle = new GUIStyle(GUI.skin.label)
                {
                    alignment = TextAnchor.MiddleCenter,
                    fontSize = 16,
                    fontStyle = FontStyle.Bold
                };
                _secondChanceTextStyle.normal.textColor = new Color(1f, 0.78f, 0.28f, 1f);
            }

            const float width = 320f;
            const float height = 36f;
            float x = (Screen.width - width) * 0.5f;
            float y = 72f;

            GUI.Box(new Rect(x, y, width, height), string.Empty, GUI.skin.box);
            GUI.Label(new Rect(x, y, width, height), bannerText, _secondChanceTextStyle);
        }

        private void OnDestroy()
        {
            Patches.SecondChanceHelpers.ResetRaidState();
            Disable();
        }

        private void Player_BeingHitAction(DamageInfo arg1, EBodyPart arg2, float arg3)
        {
            timeSinceLastHit = 0f;
            timeSinceLastHeal = 0f;
            isRegenerating = false;
        }

        private void Player_OnPlayerDeadOrUnspawn(Player deadPlayer)
        {
            Disable();
        }
    }
}
