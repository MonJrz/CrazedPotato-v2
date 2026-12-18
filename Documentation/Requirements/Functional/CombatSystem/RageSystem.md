# Rage System - Functional Requirements

**Document:** `RageSystem.md`  
**Requirement ID:** `REQ-COM-006`

## REQ-COM-006 - Rage System

### REQ-COM-006.1 - Manage Rage Meter

The system shall manage the player's Rage Meter.

**Acceptance Criteria:**
- Rage Meter ranges from 0 to 100.
- Rage Meter starts at 0.
- The current Rage value is displayed to the player.
- Rage Meter cannot exceed 100 or fall below 0.
- Rage Meter does not passively decrease while Rage Mode is inactive.
- Rage Meter values are accessible to other gameplay systems.

### REQ-COM-006.2 - Generate Rage

The player shall generate Rage through combat actions.

**Acceptance Criteria:**
- A successful Root Attack execution grants 3 Rage points, once per execution, regardless of the number of targets hit.
- A completed three-hit Root Attack Combo grants an additional 5 Rage points.
- A successful Root Bounce grants 8 Rage points.
- A successful Perfect Dodge grants 10 Rage points.
- Receiving damage grants no Rage points.
- Rage generation is disabled while Rage Mode is active.
- Rage generation cannot increase the meter beyond 100.
- Each reward is granted only once for its corresponding event.

### REQ-COM-006.3 - Activate Rage Mode

The player shall manually activate Rage Mode when the Rage Meter is full.

**Acceptance Criteria:**
- Rage Mode can only be activated when the Rage Meter reaches 100.
- Rage Mode requires explicit player input.
- Rage Mode cannot activate automatically when the meter becomes full.
- Activation fails if the player does not have sufficient physical space for the transformation.
- Failed activation preserves the Rage Meter at 100.
- Rage Mode cannot be activated while the player is Dead, Stunned, already in Rage Mode, Transforming or Exiting.

### REQ-COM-006.4 - Apply Rage Transformation

The system shall transform the player when Rage Mode is activated.

**Acceptance Criteria:**
- The player's scale increases to 1.8 times its normal scale.
- The player's damage output increases by a multiplier of 1.5.
- Root Attack range increases by a multiplier of 1.25.
- Jump height is reduced to approximately 70% of its normal value.
- Double Jump remains available.
- Rage Mode transformation parameters shall be configurable.
- The transformation must preserve the player's physical collision restrictions.

### REQ-COM-006.5 - Apply Rage Combat Effects

Rage Mode shall provide increased combat effectiveness.

**Acceptance Criteria:**
- Basic enemies can be automatically defeated through Rage Mode's increased combat power.
- Bosses cannot be automatically defeated by Rage Mode.
- Boss health and combat mechanics remain active during Rage Mode.
- Boss shield mechanics remain functional.
- Rage Mode does not bypass boss-specific combat requirements.

### REQ-COM-006.6 - Apply Rage Immunity

The player shall be immune to applicable damage sources while Rage Mode is active.

**Acceptance Criteria:**
- Rage Mode prevents damage from enemy attacks and projectiles.
- Rage Mode prevents damage from environmental hazards, including spikes, lasers, toxic liquids and crushers.
- Rage Mode does not protect the player from void falls.
- Physical collisions remain active during Rage Mode.
- The enlarged player cannot pass through narrow passages or blocking geometry when its physical body does not fit.
- Rage immunity operates independently from Damage Invulnerability and Dash Invulnerability.
- Activating Rage Mode does not reset or extend other protection sources.
- Damage Reaction cannot be triggered by attacks or hazards that are prevented from dealing damage by Rage Mode immunity.
- Attacks that do not deal damage due to Rage Mode immunity do not interrupt the player's current combat action.

### REQ-COM-006.7 - Validate Transformation Space

The system shall verify that sufficient physical space exists before transforming the player.

**Acceptance Criteria:**
- The system checks whether the enlarged player would overlap blocking geometry.
- Transformation fails if the enlarged player cannot fit in the available space.
- Failed transformation preserves the Rage Meter at 100.
- Failed transformation does not force the player through blocking geometry.
- Damage Reaction cannot be triggered by attacks or hazards that are prevented from dealing damage by Rage Mode immunity.
- Attacks that do not deal damage due to Rage Mode immunity do not interrupt the player's current combat action.

### REQ-COM-006.8 - Preserve Jump Restrictions

Rage Mode shall preserve the player's normal jump-count restrictions.

**Acceptance Criteria:**
- Double Jump remains available during Rage Mode.
- Jump height is reduced to approximately 70% of normal jump height.
- Rage Mode does not grant additional jumps.
- Rage Mode does not restore Double Jump availability.
- Root Bounce does not restore or modify Double Jump availability during Rage Mode.

### REQ-COM-006.9 - Manage Rage Mode Duration

Rage Mode shall have a limited active duration.

**Acceptance Criteria:**
- Initial Rage Mode active duration is 6 seconds.
- Rage Meter decreases linearly from 100 to 0 during the active duration.
- Rage Mode ends when the Rage Meter reaches 0.
- Rage generation is disabled while Rage Mode is active.
- Rage Mode duration shall be configurable.

### REQ-COM-006.10 - Exit Rage Mode

The system shall return the player to normal form when Rage Mode ends.

**Acceptance Criteria:**
- Rage Exit transition initially lasts 1 second.
- The player's scale gradually returns to its normal value.
- Rage immunity remains active throughout the Rage Exit transition.
- Normal vulnerability resumes after the transition ends.
- Rage Mode cannot be reactivated during Rage Exit.
- The player cannot initiate attacks, Dash or Jump during Rage Exit.
- Physical collision restrictions remain active throughout the transition.

### REQ-COM-006.11 - Manage Rage States

The Rage system shall maintain explicit transformation states.

**Acceptance Criteria:**
- Rage system states are:
  - Inactive
  - Transforming
  - Active
  - Exiting
- Only valid state transitions are permitted.
- New attacks, Dash and Jump cannot execute during Transforming or Exiting.
- Dead state takes priority over every Rage state.
- Stun prevents attacks and Dash.
- Buffered inputs are discarded if the player enters Dead, Stunned, Transforming or Exiting before those inputs can execute.
- Rage state transitions shall not bypass movement, combat or collision restrictions.