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

        private static Player player;
        private static ActiveHealthController healthController;
        private static float timeSinceLastHit = 0f;
        private static float timeSinceLastHeal = 0f;
        private static bool isRegenerating = false;
        private static float newHealRate;
        private static HealthValue currentHealth;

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
            player = Singleton<GameWorld>.Instance.MainPlayer;
            healthController = player.ActiveHealthController;
            isRegenerating = false;
            timeSinceLastHit = 0f;
            timeSinceLastHeal = 0f;
            newHealRate = 0f;
            currentHealth = null;

            player.OnPlayerDeadOrUnspawn += Player_OnPlayerDeadOrUnspawn;
            player.BeingHitAction += Player_BeingHitAction;
            healthController.EffectAddedEvent += HealthController_EffectAddedEvent;
        }

        private void HealthController_EffectAddedEvent(IHealthEffect effect)
        {
#if DEBUG
            Logger.LogWarning("Effect added is of type: " + effect.Type);
            Logger.LogWarning("The Effect state is: " + effect.State);
            Logger.LogWarning("The BodyPart is: " + effect.BodyPart);
            Logger.LogWarning("The Effect Strength is: " + effect.Strength);
#endif

            if (dadGamerPlugin.CODModeToggle.Value && !dadGamerPlugin.CODBleedingDamageToggle.Value)
            {
                if (effect is ActiveHealthController.Bleeding
                    || effect is ActiveHealthController.Fracture
                    || effect is ActiveHealthController.Pain
                    || effect is ActiveHealthController.Tremor)
                {
                    ActiveHealthController.Effect effectObj = effect as ActiveHealthController.Effect;
                    if (effectObj != null)
                    {
                        healthController.RemoveEffectFromList(effectObj);
#if DEBUG
                        Logger.LogDebug("Effect is a Fracture, Bleeding, Pain, or Tremor and has been removed");
#endif
                    }
                }
            }
        }

        private void Update()
        {
            if (PauseComponent.IsPaused)
            {
                return;
            }

            if (player == null || healthController == null)
            {
                return;
            }

            if (dadGamerPlugin.CODModeToggle.Value)
            {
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
                newHealRate = dadGamerPlugin.CODModeHealRate.Value;

                foreach (var limb in bodyPartsDict)
                {
                    BaseHealthController<ActiveHealthController.Effect>.BodyPartState bodyPartState;
                    if (healthController.BodyState.TryGetValue(limb, out bodyPartState))
                    {
                        currentHealth = bodyPartState.Health;
                        if (currentHealth != null && !currentHealth.AtMaximum && !bodyPartState.IsDestroyed)
                        {
                            currentHealth.Current = Mathf.Min(currentHealth.Current + newHealRate, currentHealth.Maximum);
                        }
                    }
                }
            }
        }

        private void Disable()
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
