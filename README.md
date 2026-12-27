# DadGamerMode (SPT 4.1.7)

This is an updated community fork of **SPT Dad Gamer Mode** updated for **Single Player Tarkov (SPT) 4.1.7** (Escape from Tarkov `0.16.9.5` / build `40743`).

> **Credits & Ownership Notice**  
> All original code and the original idea are the property of **[dvize](https://github.com/dvize/DadGamerMode)**.  
> This fork and update exist solely to keep the mod working on SPT 4.1.7.

---

## Features (F12 Configuration Manager)

Press **F12** in-game and search for **DadGamerMode** (**RDPrint-DadGamerMode 4.1.16**) to configure:

### 1. Health & Damage
- **Godmode** *(default: Off)* - Makes you invincible to all damage except fall damage.
- **No Falling Damage** *(default: Off)* - Removes all falling damage and prevents fall fractures/stuns.
- **Keep 1 Health** *(default: Off)* - Prevents selected body parts from dropping below 1 HP or being destroyed.
  - **Protected Body Parts** *(default: All; choices: All, Head And Thorax)* - Select which body parts Keep 1 Health protects.
- **Ignore Headshot Damage** *(default: Off)* - Ignores incoming headshot damage.
- **Custom Headshot Damage** *(default: Off)* - Scales headshot damage separately (overrides All-Body Damage Taken %).
  - **Headshot Damage Taken %** *(default: 100%; range: 0%–100%)* - Headshot damage percentage when Custom Headshot Damage is enabled.
- **All-Body Damage Taken %** *(default: 100%; range: 0%–100%)* - Incoming damage percentage across all body parts (100% is normal).
- **No Equipment Durability Loss** *(default: Off)* - Prevents equipped armor, ballistic plates, helmets, and visors from taking durability damage or cracking when hit.
- **Faster Med & Surgery** *(default: Off)* - Speeds up medkits, bandages, splints, stimulators, and CMS/Surv12 surgery kits (changeable mid-raid).
  - **Med & Surgery Speed** *(default: 2x Faster; choices: 2x Faster, 5x Faster, 10x Faster, Instant)* - Speed preset when Faster Med & Surgery is enabled.
- **Faster Eating & Drinking** *(default: Off)* - Speeds up food and drink animations and consumption (5x faster, changeable mid-raid).

### 2. COD Regen
- **Enable COD Mode** *(default: Off)* - Gradually regenerates lost health over time after avoiding damage.
  - **Heal Rate (HP/s)** *(default: 10; range: 0–100)* - Health restored per second while regenerating.
  - **Heal Delay (Seconds)** *(default: 10; range: 0–600)* - Seconds without taking damage before COD Mode regeneration begins.
  - **Keep Bleeds & Fractures** *(default: Off)* - When enabled, bleeding and fractures still apply while COD Mode is active.
  - **Auto-Heal Bleeds** *(default: On)* - Automatically cures light and heavy bleeding when COD Mode heals.
  - **Auto-Heal Broken Limbs** *(default: On)* - Automatically heals fractures and restores blacked limbs when COD Mode heals.
- **Stamina regen rate** *(default: 1x (Normal); choices: 1x (Normal), x2, x5, x10)* - Multiplies stamina, hands stamina, and oxygen regeneration rate.
- **Second Chance Mode** *(default: Off)* - Saves you once per raid from a lethal hit (gunshots, grenades, claymores, mines, or first sniper hit) by restoring Head/Thorax HP and granting 1.5s grace protection (resets each raid; ignored if Godmode or Keep 1 Health is active).
  - **Second Chance Restore** *(default: 1 HP; choices: 1 HP, 50% HP, 100% HP)* - HP restored to Head and Thorax when Second Chance Mode triggers (never lowers existing higher HP).
  - **Second Chance Clear Debuffs** *(default: On)* - Clears bleeds, fractures, pain, stun, and concussion when Second Chance Mode triggers.
  - **Second Chance Notification** *(default: On)* - Shows a brief on-screen popup when Second Chance Mode saves you.

### 3. Gunplay
- **Infinite Ammo** *(default: Off)* - Currently loaded ammo does not diminish when firing (supports box/internal magazines, chambers, revolvers, break-actions, and underbarrel grenade launchers).
- **Auto Reload Magazines** *(default: Off)* - Automatically refills magazines returned to your rig, pockets, or bag during a reload even with no loose ammo (skips quick-reload ground drops).
- **Unlimited Grenades** *(default: Off)* - Replenishes thrown frag, flashbang, smoke, and impact grenades back to your rig/pockets and keeps 4–9 hotbar binds (excludes tripwires).
- **No Weapon Jams / Malfunctions** *(default: Off)* - Prevents weapon jams, misfires, failures to feed/eject, and overheat malfunctions.
- **Weapon Recoil Reduction %** *(default: 0%; range: 0%–100%)* - Reduces weapon recoil kick (0% = normal recoil, 100% = zero recoil).
- **No Weapon Durability Loss** *(default: Off)* - Keeps weapons at full condition across shots and prevents overheat wear.
- **Custom Mag Load/Unload Speed** *(default: Off)* - Enables custom magazine reload and unload speed multipliers.
  - **Reload Time Multiplier** *(default: 0.85; range: 0.00–0.85)* - Magazine reload time multiplier (lower is faster, 0 is instant).
  - **Unload Time Multiplier** *(default: 0.30; range: 0.00–0.30)* - Magazine unload time multiplier (lower is faster, 0 is instant).

### 4. Combat & AI
- **Damage ignores enemy armour** *(default: Off)* - All shots and explosions from you ignore enemy armor, helmets, face shields, and ballistic plates, dealing full flesh damage without damaging enemy armor durability.
- **Enemy Damage Multiplier** *(default: 1; range: 1–20)* - Increases damage dealt to enemies (1 is normal; does not increase damage done to you).
- **Enemy Stormtrooper Aim** *(default: Off)* - Reduces aim accuracy for all AI enemies, including raid bosses (changeable mid-raid).
  - **Enemy Aim Accuracy** *(default: 50%; choices: 25%, 50%, 75%, 100%)* - Accuracy preset for all enemies when Enemy Stormtrooper Aim is enabled (100% is normal).

### 5. Movement & Survival
- **Player Movement Speed** *(default: Off)* - Multiplies your horizontal walking and sprinting speed (changeable mid-raid).
  - **Movement Speed Multiplier** *(default: 2x; choices: 2x, 3x, 4x, 5x)* - Speed preset when Player Movement Speed is enabled.
- **Infinite Stamina** *(default: Off)* - Stamina and oxygen never drain.
- **Infinite Energy** *(default: Off)* - Energy never drains so no eating is required.
- **Infinite Hydration** *(default: Off)* - Hydration never drains so no drinking is required.
- **Item Weight %** *(default: 100%; range: 0%–100%)* - Percentage of normal item weight (100% = normal; set before entering raid).
- **No Concussion / Blur / Tunnel Vision** *(default: Off)* - Disables grenade concussion, ear-ringing, flashbang stun, screen blur, and tunnel vision effects.
- **No Armor / Rig Speed & Turn Penalties** *(default: Off)* - Removes movement speed and mouse turn penalties from armor, rigs, and backpacks.

### 6. Looting Tweaks
- **Faster Loot Search** *(default: Off)* - Speeds up searching containers, rigs, pockets, and backpacks (changeable mid-raid).
  - **Loot Search Speed** *(default: 2x Faster; choices: Instant, 2x Faster, 5x Faster, 10x Faster)* - Search speed preset when Faster Loot Search is enabled.
- **Faster Container / Key Speed** *(default: Off)* - Speeds up opening containers and unlocking/opening doors (changeable mid-raid).
  - **Container / Key Speed** *(default: 2x Faster; choices: 2x Faster, 5x Faster, Instant)* - Speed preset when Faster Container / Key Speed is enabled.
- **Unlimited Key & Keycard Uses** *(default: Off)* - Prevents keys and door keycards from losing uses or being discarded when unlocking.

### 7. Hideout
- **Instant Production** *(default: Off)* - Produces hideout crafting items instantly (excludes Bitcoin farm and fuel).
- **Instant Construction** *(default: Off)* - Constructs and upgrades hideout areas instantly.

### 8. Raid Timer
- **Freeze Raid Timer** *(default: Off)* - Completely stops the raid countdown timer so you never go MIA (takes precedence over Slow Raid Timer).
- **Slow Raid Timer** *(default: Off)* - Slows down the raid countdown timer by the selected multiplier (overridden if Freeze Raid Timer is enabled).
  - **Raid Timer Speed** *(default: 2x Slower; choices: 2x Slower, 3x Slower, 4x Slower, 5x Slower)* - Countdown slowdown preset when Slow Raid Timer is enabled.

### 9. Pause
- **Enable Pause** *(default: Off)* - Enables the full game pause hotkey during raids (disabled in Hideout).
- **Auto-Pause on Alt-Tab** *(default: Off)* - Automatically pauses the raid when the game loses window focus.
- **Pause Hotkey** *(default: End)* - Hotkey to pause and unpause the entire game and raid timer.
- **Mute Audio When Paused** *(default: On)* - Mutes all game audio while paused.
- **Show Pause Banner** *(default: On)* - Displays a PAUSED overlay banner while paused.
  - **Pause Banner Position** *(default: Top; choices: Top, Center, Bottom)* - Screen position for the PAUSED banner.

### 10. Extract
- **Use any extraction point** *(default: Off)* - Allows extracting solo from any active PMC, Scav, or Co-op extraction point regardless of spawn side or faction.

### 11. Misc
- **Unlock any door** *(default: Off)* - Unlock key-locked or keycard doors, trunks, and locked containers without needing the key or keycard in your inventory (excludes non-key power/map-edge doors).
- **Predator Mode** *(default: Off)* - Cycles full-screen thermal (`White Hot`, `Black Hot`, `Fusion`, `Rainbow`) and night vision (`Green NVG`, `White Phosphor NVG`) modes during raids without equipping goggles (resets to Normal on raid exit).
  - **Vision Cycle Hotkey** *(default: H)* - Hotkey to cycle Predator Mode presets.
  - **Show Vision Mode Name Popup** *(default: On)* - Shows a brief on-screen vision mode name popup when cycling presets.
- **Odd Job Mode** *(default: Off)* - Shrinks your player height, gear, and equipped weapons proportionally while compensating movement speed (changeable mid-raid).
  - **Odd Job Height %** *(default: 25%; range: 20%–50%)* - Player height percentage when Odd Job Mode is enabled (20% = lowest safe height, 50% = half height).
- **Tiny Enemies** *(default: Off)* - Shrinks all enemies, their gear, weapons, and hitboxes proportionally (changeable mid-raid).
  - **Tiny Enemies Height %** *(default: 25%; range: 20%–50%)* - Enemy height percentage when Tiny Enemies is enabled (20% = tiny, 50% = half height).
- **Big Head Mode (Enemies Only)** *(default: Off)* - Enlarges enemy heads, helmets, and head hitboxes without affecting the player (changeable mid-raid).
  - **Big Head Size** *(default: 3x; choices: 2x, 3x, 5x)* - Enemy head and hitbox size multiplier when Big Head Mode is enabled.
- **Launch Mode (Super Ragdoll)** *(default: Off)* - Launches killed enemies backwards and slightly upward with force for comic ragdoll knockback.
  - **Ragdoll Launch Power** *(default: 10x; choices: 2x, 5x, 10x, 20x)* - Ragdoll knockback power when Launch Mode is enabled.
- **Turbo Fire Rate** *(default: Off)* - Multiplies your weapon full-auto and semi-auto fire rate (changeable mid-raid).
  - **Fire Rate Multiplier** *(default: 2x; choices: 2x, 3x, 5x, 10x)* - Fire rate multiplier when Turbo Fire Rate is enabled.
- **Moon Jump** *(default: Off)* - Multiplies player jump height so you can clear obstacles and rooftops (pairs well with No Falling Damage).
  - **Moon Jump Multiplier** *(default: 2x; choices: 2x, 3x, 4x, 5x)* - Jump height multiplier when Moon Jump is enabled.
- **Paintball Mode** *(default: Off)* - All gunfire and explosive grenade blasts/shrapnel leave bright multi-colored GoldenEye-style paint splats on walls, objects, and enemies, clipped cleanly at corners and edges with stretched droplet particles.
- **Confetti Headshots** *(default: Off)* - Headshot kills burst upward into colorful fluttering confetti and play a spatial party horn heard up to 200m away.
  - **Party Horn Ignores Occlusion** *(default: On)* - Allows distant Confetti Headshot party horns (up to 200m) to remain audible without wall or terrain muffling.
- **Kicked in the Nuts Mode** *(default: Off)* - Pitch-shifts all AI dialogue lines (Scavs, PMCs, Raiders, Rogues, and Bosses) so everyone sounds hilariously squeaky.

---

## Installation

1. Download `DadGamerMode-v4.1.16.zip` from the [Releases](https://github.com/RDPrint/DadGamerMode_SPT_4.1.7/releases) page.
2. Extract the archive into your SPT root directory so that `RDPrint.DadGamerMode.dll` is placed at:
   `BepInEx\plugins\RDPrint.DadGamerMode.dll`
3. Launch the game and press **F12** to configure **RDPrint-DadGamerMode 4.1.16**.

---

## Changelog

### v4.1.16
- **Menu & Misc Updates**: Moved **No Falling Damage** directly under **Godmode** in **1. Health & Damage** (existing `.cfg` settings carry over automatically), and added a `10x` option to **Fire Rate Multiplier** under **Turbo Fire Rate** (`11. Misc`).
- **Unofficial FIKA Joining-Client / Headless Support**: Updated raid detection so client-side raid components initialize on FIKA joining clients (`ClientNetworkGameWorld`) while keeping **Pause** solo/host-only (see release notes for which features work vs. remain host/SPT-solo only).

### v4.1.15
- **Paintball Glass Fix (`11. Misc`)**: Fixed shooting glass leaving paint splat decals floating in mid-air after the glass shatters; glass impacts now burst into colored paint droplets while letting the glass break normally.
- **Extract Mid-Raid Toggle Fix (`10. Extract`)**: Fixed toggling **Use any extraction point** mid-raid throwing a duplicate dictionary key error in `ExtractionTimersPanel.SetTime` instead of refreshing the extract list cleanly.

### v4.1.14
- **Faster Med & Surgery Movement Lock Fix (`1. Health & Damage`)**: Fixed CMS/Surv12 surgery kits and leg splints keeping you locked in place for the normal unscaled duration in the background after the sped-up animation finished, and ensured early cancellation does not consume a charge prematurely. Also synchronized active start/work state timers and per-second heal/energy/hydration rates across medkits, bandages, stimulators, and **Faster Eating & Drinking**.

### v4.1.13
- **Mod Compatibility & Stability**:
  - Improved compatibility with third-party ballistics, armor, metabolism, and health/HUD mods across **Damage ignores enemy armour**, **COD Regen**, **Second Chance Mode**, **Infinite Energy / Hydration**, and the **F12** settings menu.
  - **Instant Construction** in the Hideout now completes directly on the main game thread for cleaner stability.
- **Paintball, Visual & QoL Fixes**:
  - **Paintball Mode & Confetti Headshots** now load their textures and particle pools on demand (eliminating unnecessary startup/Hideout memory and load work when turned off) and track moving enemies/doors without attaching extra objects onto pooled character models.
  - Fixed breakable props occasionally triggering grenade paint splatters, preserved flickering/broken lamp spark effects, and added grenade paint splatters to 40mm underbarrel grenade launcher blasts.
  - **Second Chance Mode** (`1 HP` and `50% HP` presets) now restores the exact chosen HP amount even if Head or Thorax was already blacked out, and syncs health updates immediately to the HUD.
  - Turning **Tiny Enemies** or **Big Head Mode** off mid-raid (or leaving a raid) now cleanly resets all modified bot models, **Predator Mode** handles raid-exit cleanup more safely, and **Pause** ignores hotkeys while typing in menu search boxes and applies **Mute Audio When Paused** live while paused.

### v4.1.12
- **New Features — Classic Cheat Modes (`11. Misc`)**:
  - **Paintball Mode**: All gunfire and explosive grenade blasts/shrapnel leave multi-colored, surface-clipped paint splatters (including wall drips, armor/limb hits, and stretched paint droplet particles) while keeping original bullet impact sounds.
  - **Confetti Headshots** (with **Party Horn Ignores Occlusion**): Any headshot kill launches an upward burst of colorful fluttering confetti and plays a spatial party horn heard up to 200m away.
  - **Kicked in the Nuts Mode**: Pitch-shifts all AI dialogue across Scavs, PMCs, Raiders, Rogues, and Bosses while safely restoring pooled audio sources.
- **Menu & Fixes**:
  - **Collapsible F12 Sections**: All 11 sections in Configuration Manager now start collapsed and expand/collapse cleanly on click (auto-expanding during search).
  - **Unlimited Grenades Hotbar Fix**: Fixed thrown bound grenades (`4–9`) hiding their hotbar icon until opening the inventory.

### v4.1.11
- **New Features — Movement & Arcade Modes (`5. Movement & Survival` & `11. Misc`)**:
  - **Player Movement Speed** (`2x`, `3x`, `4x`, `5x`): Multiplies horizontal walk/sprint speed live mid-raid.
  - **Odd Job Mode** (`20%–50%` slider) & **Tiny Enemies** (`20%–50%` slider): Proportionally shrinks you (including gear/weapons, with speed compensation) or enemies.
  - **Big Head Mode (Enemies Only)** (`2x`, `3x`, `5x`): Enlarges enemy heads, helmets, and head hitboxes without affecting the player.
  - **Launch Mode (Super Ragdoll)** (`2x–20x`), **Turbo Fire Rate** (`2x`, `3x`, `5x`), and **Moon Jump** (`2x–5x`).
- **New Feature — Damage ignores enemy armour (`4. Combat & AI`)**: All shots and explosions from you bypass enemy armor, helmets, face shields, and ballistic plates, dealing full flesh damage directly without degrading enemy armor durability.
- **New Feature — Second Chance Mode (`2. COD Regen`)**: Saves you once per raid from a fatal hit (gunshots, grenades, claymores, landmines, or first boundary sniper hit) by restoring Head/Thorax HP (`1 HP`, `50% HP`, or `100% HP`), optionally clearing negative debuffs, granting a 1.5s grace window against multi-hit blasts, and showing a brief popup. Resets automatically at the start of every raid.
- **Pause, Menu & Fixes**: Added **Pause Banner Position** (`Top`, `Center`, `Bottom`) and +50% larger Pause banner; increased F12 section header size with underlined headings; fixed Odd Job jump judder and scaled crouch-to-stand clearance; fixed Second Chance clearing debuffs applied by the saving hit; fixed toggling **Use any extraction point** mid-raid preserving remaining raid time; and added stability guards across Raid, Auto Reload, Hideout, and player components.

### v4.1.10
- **Slow / Freeze Raid Timer Extraction Fix (`8. Raid Timer`)**: Updated **Slow Raid Timer** and **Freeze Raid Timer** to extend `SessionTime` and the escape deadline instead of shifting `StartDateTime` (`PastTime`), so extraction countdowns finish right when the HUD extract timer reaches `00:00` regardless of the raid timer multiplier.

### v4.1.9
- **Feature Parity Backport from SPT 5.0 (`v5.0.2`–`v5.0.7`)**:
  - **Health & Damage**: Added **No Equipment Durability Loss**, **Faster Med & Surgery** (`2x Faster`, `5x Faster`, `10x Faster`, `Instant`), and **Faster Eating & Drinking**.
  - **COD Regen**: Added **Stamina regen rate** (`1x (Normal)`, `x2`, `x5`, `x10`).
  - **Gunplay**: Added **Infinite Ammo**, **Auto Reload Magazines**, **Unlimited Grenades**, **No Weapon Jams / Malfunctions**, **Weapon Recoil Reduction %**, and **No Weapon Durability Loss**, and moved magazine load/unload settings here.
  - **Movement & Survival**: Added **No Concussion / Blur / Tunnel Vision** and **No Armor / Rig Speed & Turn Penalties**.
  - **Looting Tweaks**: Added **Faster Container / Key Speed** and **Unlimited Key & Keycard Uses**.
  - **Raid Timer**: Added **Freeze Raid Timer** and **Slow Raid Timer** (`2x Slower`–`5x Slower`) with smooth sub-tick timer tracking.
  - **Extract**: Added **Use any extraction point** (extract solo from any PMC, Scav, or Co-op extract).
  - **Misc**: Added **Unlock any door** (keyless unlock on key/keycard doors, trunks, and containers) and **Predator Mode** (default hotkey `H` with optional **Show Vision Mode Name Popup**).
  - **Menu & Stability**: Reorganized the F12 menu into 11 bold, spaced sections (preserving existing settings), fixed **COD Regen** making players unkillable when **Godmode** and **Keep 1 Health** were disabled, fixed cascading debuff removal bounds in COD Mode, and added defensive exception guards on Hideout patches.

### v4.1.8
- Added **Faster Loot Search** and **Auto-Pause on Alt-Tab**; hardened **Keep 1 Health** patch priority and damage clamping.

---

## License

MIT License — see [LICENSE.txt](LICENSE.txt). Original mod by **dvize**.
