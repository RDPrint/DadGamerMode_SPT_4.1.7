# DadGamerMode (SPT 4.1.7)

This is an updated community fork of **SPT Dad Gamer Mode** updated for **Single Player Tarkov (SPT) 4.1.7** (Escape from Tarkov `0.16.9.5` / build `40743`).

> **Maintenance Notice:** `v4.1.8` is the final release for **SPT 4.1.7**. Ongoing development has moved to **[DadGamerMode_SPT_5.0](https://github.com/RDPrint/DadGamerMode_SPT_5.0)**.

> **Credits & Ownership Notice**  
> All original code and the original idea are the property of **[dvize](https://github.com/dvize/DadGamerMode)**.  
> This fork and update exist solely to keep the mod working on SPT 4.1.7.

---

## Features (F12 Configuration Manager)

Press **F12** in-game and look for **RDPrint-DadGamerMode 4.1.8** to configure:

- **1. Health**
  - **Godmode**: Invincible to all damage except fall damage.
  - **Keep 1 Health** (`All` / `Head And Thorax`): Prevents selected body parts from dropping below 1 HP or being destroyed.
  - **Ignore Headshot Damage**: Negates incoming headshot damage.
  - **Percentage Headshot Damage** / **% Damage Received Value (Only Head)** / **% Damage Received Value (All Body)**: Scale incoming damage percentages independently.
- **2. COD**
  - **CODMode**: Automatically regenerates body part HP over time after avoiding damage for **CODMode Heal Wait** seconds.
  - **CODMode Bleeding Damage**: Toggle whether bleeding and fractures still apply while COD Mode is active.
  - **CODMode Auto Heal Bleeds**: Automatically cures light and heavy bleeding when COD Mode heals.
  - **CODMode Auto Heal Broken Limbs**: Automatically cures fractures and restores broken/blacked limbs when COD Mode heals.
- **3. QOL**
  - **No Falling Damage**: Removes fall damage.
  - **Infinite Stamina / Energy / Hydration**: Prevents stamina, hands stamina, oxygen, energy, and hydration drain.
  - **Instant Production / Instant Construction**: Instantly completes hideout item crafting (excluding Bitcoin farm/fuel) and hideout area construction/upgrades.
  - **Enable Reload/Unload Mag Speed**: Adjust magazine load/unload time multipliers.
  - **Enemy Damage Multiplier**: Scale damage dealt to enemies.
  - **Item Total Weight %**: Scale total carried equipment weight.
  - **Enemy Stormtrooper Aim** & **Enemy Aim Accuracy** (`25%`, `50%`, `75%`, `100%`): Reduces aim accuracy for all AI enemies including raid bosses, changeable live mid-raid.
  - **Faster Loot Search** & **Loot Search Speed** (`Instant`, `2x Faster`, `5x Faster`, `10x Faster`): Speeds up or makes instant searching containers, rigs, pockets, and backpacks, changeable live mid-raid.
- **4. Pause**
  - **Enable Pause**: Enables full in-raid pausing.
  - **Auto-Pause on Alt-Tab**: Automatically pauses the raid when the game loses window focus (e.g., Alt-Tab).
  - **Pause Hotkey** (default: **`End`**): Selectable hotkey to freeze/unfreeze the entire game during a raid (disabled in Hideout). Freezes simulation, AI, physics, health/effect ticks, player input, and game audio, and pauses the raid countdown timer and time-of-day until resumed.
  - **Mute Audio When Paused**: Mutes all game audio while paused.
  - **Show Pause Banner**: Displays a centered `PAUSED` banner with elapsed pause time and the resume hotkey.

---

## Installation

1. Download `DadGamerMode-v4.1.8.zip` from the [Releases](https://github.com/RDPrint/DadGamerMode_SPT_4.1.7/releases) page.
2. Extract the archive into your SPT root directory (e.g., `D:\SPT\`) so that `RDPrint.DadGamerMode.dll` is placed at:
   `BepInEx\plugins\RDPrint.DadGamerMode.dll`
3. Launch the game and press **F12** to configure **RDPrint-DadGamerMode 4.1.8**.

---

## Changelog

### v4.1.8 (Final SPT 4.1.7 Release)
- **New Feature — Faster Loot Search (`3. QOL`)**: Added a **Faster Loot Search** toggle and **Loot Search Speed** dropdown (`Instant`, `2x Faster`, `5x Faster`, `10x Faster`) to speed up searching containers, rigs, pockets, and backpacks (changeable live mid-raid).
- **New Feature — Auto-Pause on Alt-Tab (`4. Pause`)**: Added an **Auto-Pause on Alt-Tab** toggle that automatically pauses the raid if the game loses window focus.
- **Keep 1 Health Hardening**: Increased Harmony patch priority (`Priority.First`) and added `NaN`/`Infinity` damage guards so other health or combat mods cannot bypass **Keep 1 Health** protection.

### v4.1.7
- **COD Mode Bleed & Limb Fix + Toggles (`2. COD`)**: Fixed COD Mode curing of light bleeds, heavy bleeds, fractures, and broken/blacked limbs, and added separate **CODMode Auto Heal Bleeds** and **CODMode Auto Heal Broken Limbs** checkboxes.
- **New Feature — Enemy Stormtrooper Aim (`3. QOL`)**: Added an **Enemy Stormtrooper Aim** toggle and **Enemy Aim Accuracy** dropdown (`25%`, `50%`, `75%`, `100%`) that scales AI aim scatter (including raid bosses) live mid-raid.
- **Keep 1 Health Fix**: Fixed **Keep 1 Health** (both `"All"` and `"Head And Thorax"` modes) so protected body parts clamp cleanly at **1 HP** and cannot be dropped below 1 HP or killed via spillover damage or lethal checks.
- **Fix — Fall Damage & Weight Scaling**: Fixed an issue where leaving **No Falling Damage** disabled forced your safe fall height down as if you were heavily overweight, instead of scaling normally with your actual or reduced weight.
- **New Feature — Full Raid Pause (`4. Pause`)**:
  - Added **Enable Pause** toggle and selectable **Pause Hotkey** (defaulting to **`End`**) in the F12 menu.
  - Freezes the entire game (`Time.timeScale = 0`, `GameWorld` ticks, `ActiveHealthController.ManualUpdate`, and player controls) during active raids without allowing Hideout pausing.
  - Freezes and shifts `GameTimer`, `EndByTimerScenario`, UI `TimerPanel` countdowns, and `GameDateTime` on unpause so the raid timer and time-of-day resume from the exact second you paused.
  - Added **Mute Audio When Paused** (`AudioListener.pause`) and **Show Pause Banner** (`PAUSED` overlay with pause duration and resume prompt).
- Changed BepInEx Mod GUID to `com.rdprint.DadGamerMode` (menu display is **RDPrint-DadGamerMode 4.1.7** per sp-mod.com naming guidelines).
- Updated patches and features (`ApplyDamage`, `DestroyBodyPart`, `CODMode`, `MagReloadSpeed`, `InstantConstructionPatch`, `InstantProductionPatch`, `OnWeightUpdatedPatch`) for SPT 4.1.7 APIs.
- Fixed headshot percentage stacking, `Keep1Health` `AtMinimum` gating, framerate-independent COD regeneration, and `MagReloadSpeed` config value restoration.

---

## License

MIT License — see [LICENSE.txt](LICENSE.txt). Original mod by **dvize**.
