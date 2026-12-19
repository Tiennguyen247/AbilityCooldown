# Ability Cooldown System (Unity 6 / C#)

A lightweight 2D Unity prototype demonstrating independent ability cooldowns, activation conditions, timestamp-based timers, and event-driven TextMeshPro UI.

## Folder Structure
- `Assets/AbilityCooldownPrototype/Data/` — `Dash` and `Nova` `AbilityDefinition` assets
- `Assets/AbilityCooldownPrototype/Scenes/AbilityPrototype_2D.unity` — Main prototype scene
- `Assets/AbilityCooldownPrototype/Scripts/Core/` — `AbilityDefinition.cs`, `PlayerVitals.cs`
- `Assets/AbilityCooldownPrototype/Scripts/Abilities/` — `AbilitySlot.cs`, `AbilityLoadoutController.cs`
- `Assets/AbilityCooldownPrototype/Scripts/UI/` — `AbilitySlotUI.cs`, `ResourceBarUI.cs`

## Setup
1. Open `AbilityPrototype_2D.unity` in Unity 6.
2. Confirm **Player Settings → Player → Active Input Handling** is set to **Both** (required for legacy `Input.GetKeyDown`).
3. Verify `Systems` has `PlayerVitals` and `AbilityLoadoutController` wired to `Slot_Dash` and `Slot_Nova`.
4. Verify `AbilitySlotUI_1` and `AbilitySlotUI_2` reference their respective slots, `CooldownOverlay` (Filled / Radial 360), TMP texts, and `CanvasGroup`.

## Controls
- `1` / `2`: Activate `Dash` / `Nova`
- `K`: Toggle alive / dead state
- `R`: Reset vitals and all cooldown slots
