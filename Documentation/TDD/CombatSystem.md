# Player Combat Architecture - Technical Design Document

**Project:** Crazed Potato  
**Engine:** Unity 6  
**Language:** C#  
**Status:** Architecture Approved  
**Scope:** Player Systems Architecture

---

# 1. Purpose

This document defines the technical architecture for the player's movement, combat, damage, protection, Rage Mode, action validation, and respawn systems.

It establishes:

- Component responsibilities.
- State ownership.
- Component dependencies.
- Communication through direct references and C# events.
- Public operation requests.
- Action validation and priorities.
- Initialization and gameplay flows.
- Death and respawn behavior.

The architecture must preserve separation of responsibilities, avoid unnecessary circular dependencies, and support future expansion.

# 2. Architecture Principles

The architecture follows these principles:

1. **Single State Ownership:** Each component is the sole authority over its internal state.
2. **Encapsulation:** Other components may request operations or read exposed state, but cannot directly modify another component's internal state.
3. **Direct References:** Used when one component must request a concrete operation from another.
4. **C# Events:** Used to notify other components about state changes, interruptions, and significant occurrences.
5. **Centralized Action Validation:** `PlayerActionValidator` evaluates whether player actions are permitted.
6. **No Unnecessary Abstraction:** No global Event Bus, Service Locator, dependency injection framework, or additional architecture classes.
7. **Physics Ownership:** `PlayerController` is the only component allowed to modify the player's Rigidbody directly.
8. **Death Priority:** Dead state overrides all normal player actions and temporary states.

# 3. Component Architecture

The player system consists of nine components.

## 3.1 PlayerController

**Responsibility:** Manage player movement and physical behavior.

Owns:

- Horizontal movement.
- Orientation.
- Ground detection.
- Jump and Double Jump.
- Remaining jump count.
- Rigidbody velocity and physical forces.
- Z-axis movement restrictions.
- Physical modifications requested by other components.

Public operation requests:

- Apply Dash movement.
- Apply damage knockback.
- Apply Root Bounce impulse.
- Apply and restore Rage physical modifications.
- Restore position and physical state during respawn.

Dependencies:

- `PlayerActionValidator` for Jump validation.

Restrictions:

- Must remain the only component that directly modifies the player's Rigidbody.
- Must not manage combat, Dash, Rage, health, or protection states.

## 3.2 PlayerHealth

**Responsibility:** Manage player health, damage intake, and death.

Owns:

- Current health.
- Maximum health.
- Damage application.
- Death state.
- `IsDead`.

Initial values:

- Maximum health: 100 HP.
- Initial health: 100 HP.

Dependencies:

- `PlayerProtectionController`.

Events:

- `OnDamageReceived`
- `OnDeath`
- Health-change notification.

Rules:

- Checks applicable protection before applying damage.
- Rejects damage when protection applies.
- Sets `IsDead = true` when health reaches zero.
- Must establish Dead before notifying listeners.
- Does not initiate Damage Reaction for lethal damage.
- Does not permit additional damage while Dead.

## 3.3 PlayerDamageReaction

**Responsibility:** Manage the player's reaction to valid damage.

Owns:

- Damage Reaction active state.
- Reaction duration.
- Reaction timing.

Initial duration:

- 0.25 seconds (15 frames at 60 FPS).
- Configurable.

Dependencies:

- `PlayerHealth`.
- `PlayerController` for knockback requests.

Events:

- `OnDamageReactionStarted`
- `OnDamageReactionEnded`

Behavior:

1. Receives `OnDamageReceived`.
2. Checks whether the player is Dead.
3. If not Dead, starts Damage Reaction.
4. Requests knockback from `PlayerController`.
5. Emits `OnDamageReactionStarted`.

Subscribers:

- `PlayerCombatController`.
- `PlayerDashController`.

Rules:

- Cannot be canceled by Jump, Dash, or Attack.
- Inputs during Damage Reaction are discarded.
- Dead interrupts Damage Reaction immediately.
- Does not directly modify Combat or Dash states.
- Does not start if the player has died.

## 3.4 PlayerCombatController

**Responsibility:** Manage Root Attack, Root Attack Combo, and Root Bounce.

Owns:

- Attack execution state.
- Startup, Active, and Recovery.
- Combo sequence and current hit.
- Input buffer.
- Target detection.
- Damage application to targets.
- Enemy knockback requests.
- Root Bounce interaction.
- Attack interruption and cancellation eligibility.
- Rage generation from attacks.

Dependencies:

- `PlayerController` for physical movement requests.
- `PlayerRageController` for Rage generation.
- `PlayerActionValidator` for action validation.

Events:

- `OnAttackStarted`
- `OnAttackEnded`
- Attack interruption and cancellation notifications.

Subscribers:

- `OnDamageReactionStarted` from `PlayerDamageReaction`.
- Attack cancellation request from `PlayerDashController`.

Rules:

- Sole authority over combo progression.
- Root Bounce is a specialized Root Attack execution.
- Root Bounce does not advance or consume the combo sequence.
- Damage Reaction can interrupt any attack phase.
- First and second combo Recovery can be canceled by Jump or Dash.
- Third combo Recovery cannot be canceled by Jump or Dash.
- Root Bounce Recovery can be canceled by Jump or Dash.

## 3.5 PlayerDashController

**Responsibility:** Manage Dash execution, cooldown, aerial availability, and Perfect Dodge.

Owns:

- Dash state.
- Dash duration.
- Cooldown.
- Aerial Dash availability.
- Perfect Dodge detection.
- Perfect Dodge reward eligibility.

Initial values:

- Dash duration: 0.167 seconds.
- Invulnerability: 0.100–0.117 seconds.
- Cooldown: 0.350 seconds.
- Perfect Dodge window: 0.100 seconds before expected impact.
- Slow Motion reward: 0.150 seconds.

Dependencies:

- `PlayerController` for physical Dash movement.
- `PlayerProtectionController` for Dash Invulnerability.
- `PlayerActionValidator` for Dash validation.
- `PlayerRageController` for Perfect Dodge Rage rewards.

Events:

- `OnDashStarted`
- `OnDashEnded`
- `OnAttackCancellationRequested`

Subscribers:

- `PlayerCombatController` listens for attack cancellation requests.
- `PlayerDashController` listens to `OnDamageReactionStarted`.

Rules:

- Ground and aerial Dash share cooldown.
- Only one aerial Dash is permitted per airborne period.
- Landing restores aerial availability but does not bypass cooldown.
- Damage Reaction can interrupt Dash.
- Interrupted Dash retains its cooldown.
- Dash cancellation follows attack-specific Recovery rules.

## 3.6 PlayerRageController

**Responsibility:** Manage Rage Meter, Rage Mode states, and Rage modifiers.

Owns:

- Rage Meter.
- Rage activation eligibility.
- Rage states.
- Transformation timing.
- Rage duration.
- Damage and attack modifiers.
- Rage-related boss interaction notifications.

States:

- Inactive.
- Transforming.
- Active.
- Exiting.

Initial values:

- Rage Meter maximum: 100.
- Transforming: 0.5 seconds.
- Active: 6 seconds.
- Exiting: 1 second.
- Total duration: 7.5 seconds.

Dependencies:

- `PlayerController` for physical modifications.
- `PlayerProtectionController` for Rage Immunity.
- `PlayerActionValidator` for Rage activation validation.

Rules:

- Rage can only be activated at 100 Meter.
- Physical space must be sufficient before transformation.
- Failed activation does not consume the Meter.
- Meter depletion occurs only during Active.
- No Rage is generated during Rage Mode.
- Death cancels Rage immediately and sets Meter to zero.
- Transforming and Exiting block Attack, Dash, and Jump.
- Immunity begins at Transforming and ends after Exiting.

## 3.7 PlayerProtectionController

**Responsibility:** Manage independent player protection sources.

Owns:

- Damage Invulnerability.
- Dash Invulnerability.
- Rage Immunity.
- Their respective timers and active states.

Rules:

- Each protection source is independent.
- Activating one protection must not reset or extend another.
- `PlayerHealth` queries this component before applying damage.
- Protection decisions must distinguish between the applicable damage sources.

Protection behavior:

- Damage Invulnerability blocks normal incoming damage.
- Dash Invulnerability blocks damage during its active window.
- Rage Immunity blocks enemy, projectile, and environmental hazard damage.
- Void falls remain fatal during Rage.

## 3.8 PlayerActionValidator

**Responsibility:** Centralize action eligibility and simultaneous-action priorities.

Public methods:

```csharp
bool CanAttack();
bool CanDash();
bool CanJump();
bool CanActivateRage();
bool CanCancelAttack();
```

Owns:

- Read-only action validation context.
- Global action eligibility rules.
- Simultaneous-action priority decisions.

The context must contain the necessary state information from:

- `PlayerHealth`.
- `PlayerDamageReaction`.
- `PlayerRageController`.
- `PlayerCombatController`.
- `PlayerDashController`.
- `PlayerController`.

To avoid circular dependencies:

- Components publish relevant state changes through C# events.
- `PlayerActionValidator` subscribes to those notifications.
- The Validator maintains its read-only state context.
- Components request validation from the Validator.
- The Validator does not directly query component references during validation.

The context is implemented within `PlayerActionValidator`; no additional class is introduced.

Rules:

- Returns validation results only.
- Never executes actions.
- Never modifies component states.
- Does not manage movement.
- Does not manage jump count.
- Does not own combo or Dash cancellation state.

## 3.9 PlayerRespawnController

**Responsibility:** Coordinate checkpoint registration and player respawn.

Owns:

- Last activated checkpoint reference.
- Level starting spawn fallback.
- Respawn sequence orchestration.

Dependencies:

- `PlayerHealth`.
- `PlayerController`.
- `PlayerDamageReaction`.
- `PlayerCombatController`.
- `PlayerDashController`.
- `PlayerRageController`.
- `PlayerProtectionController`.

Events:

- Subscribes to `PlayerHealth.OnDeath`.

Rules:

- Requests restoration through public component methods.
- Does not directly modify another component's internal state.
- Keeps the player Dead until all restoration operations finish.
- Does not remove progression, XP, currency, items, or completed activities.

# 4. Component Communication and Dependencies

## 4.1 Dependency Rules

| Source | Destination | Communication | Purpose |
|---|---|---|---|
| PlayerHealth | PlayerProtectionController | Direct reference | Query applicable protection |
| PlayerHealth | PlayerDamageReaction | C# event | Notify valid damage |
| PlayerHealth | PlayerRespawnController | C# event | Notify death |
| PlayerDamageReaction | PlayerController | Direct reference | Request knockback |
| PlayerDamageReaction | PlayerCombatController | C# event | Notify attack interruption |
| PlayerDamageReaction | PlayerDashController | C# event | Notify Dash interruption |
| PlayerCombatController | PlayerController | Direct reference | Request physical movement |
| PlayerCombatController | PlayerRageController | Direct reference | Request Rage generation |
| PlayerCombatController | PlayerActionValidator | Direct reference | Request action validation |
| PlayerDashController | PlayerController | Direct reference | Request Dash movement |
| PlayerDashController | PlayerProtectionController | Direct reference | Activate Dash Invulnerability |
| PlayerDashController | PlayerRageController | Direct reference | Request Perfect Dodge reward |
| PlayerDashController | PlayerActionValidator | Direct reference | Request Dash validation |
| PlayerDashController | PlayerCombatController | C# event | Request attack cancellation |
| PlayerRageController | PlayerController | Direct reference | Request physical modifications |
| PlayerRageController | PlayerProtectionController | Direct reference | Manage Rage Immunity |
| PlayerRageController | PlayerActionValidator | Direct reference | Request Rage validation |
| PlayerController | PlayerActionValidator | Direct reference | Request Jump validation |
| PlayerRespawnController | Restoration components | Direct references | Coordinate restoration |
| PlayerActionValidator | State publishers | C# event subscriptions | Maintain validation context |

## 4.2 Circular Dependency Prevention

The architecture must avoid direct bidirectional dependencies.

Examples:

- Damage Reaction does not directly control Combat or Dash.
- Dash does not directly modify Combat state.
- Action Validator does not query component references during validation.
- Combat and Dash publish notifications when their states change.
- State ownership remains with the component that publishes the state.

A component may request an operation from another component without acquiring ownership of that component's state.

# 5. Action Validation Rules

## 5.1 Global Restrictions

| Condition | Attack | Dash | Jump | Rage |
|---|---|---|---|---|
| Dead | Blocked | Blocked | Blocked | Blocked |
| Damage Reaction | Blocked | Blocked | Blocked | Blocked |
| Rage Transforming | Blocked | Blocked | Blocked | Blocked |
| Rage Exiting | Blocked | Blocked | Blocked | Blocked |
| Stunned | Blocked | Blocked | Allowed | Allowed, subject to other conditions |

Additional restrictions:

- Dash cooldown blocks Dash.
- Aerial Dash availability is checked by `PlayerDashController`.
- Jump count is checked by `PlayerController`.
- Rage Meter and physical space are checked by `PlayerRageController`.
- Attack Recovery cancellation rules are checked against the current attack state.
- Movement remains managed directly by `PlayerController`.

## 5.2 Simultaneous Action Priority

Priority rules:

1. Dead has absolute priority.
2. Damage Reaction overrides normal combat actions.
3. Rage Transforming and Exiting block new combat and movement actions.
4. During eligible Attack Recovery, Dash has priority over Jump when both are requested simultaneously.
5. Attack-specific cancellation restrictions remain authoritative.

# 6. Gameplay Flows

## 6.1 Player Initialization

1. All nine components are initialized.
2. `PlayerController` initializes Rigidbody, Input System, movement, jump, and ground detection.
3. `PlayerHealth` initializes at 100 HP and not Dead.
4. `PlayerProtectionController` initializes protections as inactive.
5. `PlayerDamageReaction` initializes its state and subscribes to damage notifications.
6. `PlayerCombatController` initializes attack and combo state and subscribes to Damage Reaction events.
7. `PlayerDashController` initializes Dash availability and subscribes to Damage Reaction events.
8. `PlayerRageController` initializes Meter at zero and state as Inactive.
9. `PlayerActionValidator` initializes its context and event subscriptions.
10. `PlayerRespawnController` initializes checkpoint and starting spawn references.
11. All components confirm initialization before player control is enabled.

Initialization must not depend on the accidental execution order of Unity's `Start()` methods.

## 6.2 Action Validation and Execution

1. Player requests an action.
2. Responsible component receives the request.
3. Component calls the appropriate Validator method.
4. Validator evaluates its current context.
5. Validator returns `true` or `false`.
6. If permitted, the responsible component executes the action.
7. If rejected, the request is discarded.

## 6.3 Damage and Damage Reaction

1. Damage source requests damage through `PlayerHealth`.
2. Health checks `PlayerProtectionController`.
3. If protected, damage is rejected.
4. Otherwise, health is reduced.
5. `OnDamageReceived` is emitted.
6. If health reaches zero:
   - `IsDead` becomes true.
   - `OnDeath` is emitted.
   - Damage Reaction does not start.
7. If the player survives:
   - Damage Reaction starts.
   - `OnDamageReactionStarted` is emitted.
   - Knockback is requested from `PlayerController`.
   - Combat and Dash interrupt their own active states.

## 6.4 Root Attack and Combo

1. Player requests Attack.
2. `PlayerCombatController` requests validation.
3. If permitted, it selects the next combo hit.
4. Executes Startup, Active, and Recovery.
5. During Active, targets are detected and damage is applied.
6. Rage generation is awarded according to the attack rules.
7. First and second Recovery permit Jump or Dash cancellation.
8. Third Recovery does not permit either cancellation.
9. Combo resets after the third Recovery.

## 6.5 Root Bounce

1. Player performs a downward Root Attack while airborne.
2. Combat identifies Root Bounce.
3. Executes the normal attack phases.
4. During Active, targets are checked for the `Bounce` tag.
5. Valid enemy targets receive reduced damage, Stun, and player bounce.
6. Valid objects receive player bounce only.
7. PlayerController applies the vertical impulse.
8. Successful Root Bounce grants 8 Rage.
9. Recovery completes.

Root Bounce does not advance the combo or restore Double Jump.

## 6.6 Dash and Perfect Dodge

1. Player requests Dash.
2. Dash requests validation.
3. If permitted, Dash begins.
4. Dash requests Dash Invulnerability from ProtectionController.
5. Dash requests movement from PlayerController.
6. Perfect Dodge eligibility is evaluated.
7. Successful Perfect Dodge triggers Slow Motion and grants 10 Rage.
8. Dash ends and cooldown remains active.

Dash duration, protection duration, and cooldown remain independent values.

## 6.7 Rage Mode

1. Player requests Rage.
2. Rage requests validation.
3. Checks Meter at 100.
4. Checks physical space.
5. If valid, enters Transforming.
6. Activates Rage Immunity.
7. Requests physical transformation from PlayerController.
8. Enters Active for 6 seconds.
9. Meter depletes linearly to zero.
10. Enters Exiting for 1 second.
11. Requests physical restoration.
12. Disables Rage Immunity.
13. Returns to Inactive.

Boss interaction:

- Boss evades Rage activation for approximately 2–3 seconds.
- Boss shield reduces Rage damage by approximately 90%.
- Shield can be broken through Root Bounce or the counterattack following Perfect Dodge.
- Shield break starts a 3-second vulnerability window.
- Vulnerability duration is not extended by additional hits.

## 6.8 Death and Respawn

1. Health reaches zero.
2. `IsDead` becomes true.
3. `OnDeath` is emitted.
4. RespawnController starts the restoration sequence.
5. Active actions and temporary states are canceled.
6. Checkpoint or level starting spawn is selected.
7. PlayerController restores position and physical state.
8. Combat, Dash, Damage Reaction, Rage, and Protection restore their states.
9. Health restores maximum HP.
10. `IsDead` becomes false only after all restoration is complete.
11. Player control is reactivated.

Progression is preserved.

## 6.9 Checkpoints

1. Player enters a checkpoint trigger.
2. Checkpoint notifies RespawnController.
3. RespawnController registers the checkpoint.
4. Checkpoint becomes activated.
5. A later checkpoint replaces the previous one.

Checkpoint activation does not automatically restore health.

# 7. State Ownership Summary

| State | Owner |
|---|---|
| Movement and grounded state | PlayerController |
| Jump count | PlayerController |
| Health and Dead | PlayerHealth |
| Damage Reaction | PlayerDamageReaction |
| Attack and combo | PlayerCombatController |
| Root Bounce execution | PlayerCombatController |
| Dash and cooldown | PlayerDashController |
| Perfect Dodge | PlayerDashController |
| Rage Meter and Rage states | PlayerRageController |
| Damage, Dash, and Rage protections | PlayerProtectionController |
| Action validation context | PlayerActionValidator |
| Checkpoint and respawn orchestration | PlayerRespawnController |

# 8. Implementation Constraints

The implementation must follow these constraints:

1. Preserve the existing `PlayerController` class name.
2. Do not move existing movement and jump responsibilities into another component.
3. Do not allow multiple components to modify the Rigidbody directly.
4. Do not duplicate state ownership.
5. Do not use a global Event Bus.
6. Do not introduce additional classes without a demonstrated architectural need.
7. Use C# events for notifications and state changes.
8. Use direct references for concrete operation requests.
9. Keep action validation centralized.
10. Ensure event subscriptions are established and removed correctly.
11. Ensure initialization completes before enabling player control.
12. Preserve all gameplay requirements documented in the Functional Requirements.

# 9. Implementation Order

Implementation should proceed incrementally, with testing after each stage.

| Stage | Component / System | Main Objective |
|---|---|---|
| 1 | PlayerActionValidator | Establish action validation context and rules |
| 2 | PlayerProtectionController | Implement independent protection sources |
| 3 | PlayerHealth | Implement health, damage, and death |
| 4 | PlayerDamageReaction | Implement damage interruption and knockback requests |
| 5 | PlayerCombatController | Implement Root Attack and combo |
| 6 | Root Bounce | Implement specialized attack interaction |
| 7 | PlayerDashController | Implement Dash and Perfect Dodge |
| 8 | PlayerRageController | Implement Rage Meter and Rage Mode |
| 9 | PlayerRespawnController | Implement checkpoints and respawn orchestration |
| 10 | Integration | Validate communication, priorities, and complete gameplay flows |

The existing `PlayerController` will be adapted only where necessary to expose the approved physical operation requests and validation integration.

# 10. Acceptance Criteria for Architecture

The architecture is considered correctly implemented when:

- All nine components have clearly separated responsibilities.
- Each component owns its designated states.
- No unnecessary circular dependencies remain.
- Events notify state changes and interruptions correctly.
- Direct references are limited to concrete operation requests.
- PlayerActionValidator correctly evaluates all global restrictions and priorities.
- PlayerController remains the sole Rigidbody authority.
- Damage, protection, combat, Dash, Rage, and respawn flows follow this document.
- Existing movement and jump functionality remains operational.
- Unity PlayMode and EditMode tests validate the implemented behavior.

