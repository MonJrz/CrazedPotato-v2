# Root Bounce - Functional Requirements

**Document:** `RootBounce.md`  
**Requirement ID:** `REQ-COM-003`

## REQ-COM-003 - Root Bounce

### REQ-COM-003.1 - Execute Root Bounce

The player shall execute Root Bounce through a downward Root Attack while airborne.

**Acceptance Criteria:**
- Root Bounce is a specialized variant of Root Attack.
- Root Bounce reuses the Root Attack execution states: Startup, Active and Recovery.
- Root Bounce is triggered by the downward Root Attack input while airborne.
- No separate input is required.
- Root Bounce takes priority over Root Attack Combo.
- Executing Root Bounce does not consume or advance the combo sequence.
- Root Bounce cannot be executed while grounded.

### REQ-COM-003.2 - Identify Valid Bounce Targets

Root Bounce shall interact only with valid targets.

**Acceptance Criteria:**
- Valid targets are enemies and environmental objects with the Unity tag `Bounce`.
- Targets without the `Bounce` tag cannot trigger Root Bounce interactions.
- A target can trigger only one Root Bounce interaction per attack execution.
- The system shall correctly identify the target even when the detected collider belongs to a child GameObject.

### REQ-COM-003.3 - Apply Reduced Damage to Enemies

Root Bounce shall apply reduced damage to valid enemy targets.

**Acceptance Criteria:**
- Enemies with the `Bounce` tag receive configurable damage lower than standard Root Attack damage.
- Environmental objects receive no damage.
- Damage is applied only once per target per attack execution.
- Bosses do not receive the normal Root Bounce Stun effect.
- A successful Root Bounce against a boss can trigger the boss shield-breaking mechanic when its shield is active.

### REQ-COM-003.4 - Apply Stun to Eligible Enemies

Root Bounce shall temporarily stun valid enemy targets.

**Acceptance Criteria:**
- Valid enemies receive Stun for an initially configurable duration of 0.8–1.0 seconds.
- Environmental objects do not receive Stun.
- Bosses are excluded from the normal Root Bounce Stun effect.
- Stun durations do not accumulate.
- Applying Root Bounce to an already stunned enemy does not automatically extend its current Stun duration.

### REQ-COM-003.5 - Apply Vertical Bounce Impulse

Root Bounce shall apply an upward impulse to the player after a successful interaction with a valid target.

**Acceptance Criteria:**
- Hitting an enemy with the `Bounce` tag applies a configurable upward impulse.
- Hitting an environmental object with the `Bounce` tag applies a configurable upward impulse.
- Hitting the ground without a valid target does not apply an upward impulse.
- Hitting a target without the `Bounce` tag does not apply an upward impulse.
- Root Bounce does not restore or modify Double Jump availability.
- Root Bounce does not grant additional jumps.

### REQ-COM-003.6 - Cancel Root Bounce Recovery

The player shall be able to cancel Root Bounce Recovery through permitted movement actions.

**Acceptance Criteria:**
- Jump can cancel Root Bounce Recovery.
- Dash can cancel Root Bounce Recovery.
- Jump and Dash retain their own availability and cooldown restrictions.
- Root Bounce cancellation does not reset or modify Dash cooldown.
- Root Bounce cancellation does not restore Double Jump availability.
- Root Bounce cancellation does not modify the Root Attack Combo sequence.

### REQ-COM-003.7 - Configure Root Bounce Parameters

Root Bounce shall expose configurable parameters.

**Acceptance Criteria:**
- Reduced damage, Stun duration and vertical impulse can be configured without modifying core attack logic.
- Root Bounce shall reuse the configurable execution timing of Root Attack unless explicitly overridden.