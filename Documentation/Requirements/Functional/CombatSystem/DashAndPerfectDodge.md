# Dash and Perfect Dodge - Functional Requirements

**Document:** `DashAndPerfectDodge.md`  
**Requirement ID:** `REQ-COM-004`

## REQ-COM-004 - Dash and Perfect Dodge

### REQ-COM-004.1 - Execute Dash

The player shall be able to perform a Dash while grounded or airborne.

**Acceptance Criteria:**
- Dash can be executed while grounded and airborne.
- Initial Dash duration is 0.167 seconds (10 frames at 60 FPS).
- Dash movement speed and distance are configurable.
- Dash movement is restricted to the X axis.
- Dash cannot be executed while Dead, Stunned, Transforming or Exiting Rage Mode.
- Dash follows its own availability and cooldown restrictions.

### REQ-COM-004.2 - Restrict Aerial Dash Usage

The player shall be allowed to perform only one aerial Dash per airborne period.

**Acceptance Criteria:**
- Only one aerial Dash can be executed before landing.
- Landing restores aerial Dash availability.
- Landing does not bypass an active Dash cooldown.
- Aerial Dash availability and Dash cooldown are tracked independently.

### REQ-COM-004.3 - Apply Dash Invulnerability

Dash shall provide temporary invulnerability during its execution.

**Acceptance Criteria:**
- Initial Dash invulnerability duration is configurable, starting at 0.100–0.117 seconds (6–7 frames at 60 FPS).
- Dash invulnerability prevents damage from applicable enemy attacks and projectiles.
- Dash invulnerability does not protect the player from void falls.
- Dash invulnerability is independent of damage-based invulnerability and Rage Mode immunity.
- Receiving damage or activating another protection source does not reset or extend Dash invulnerability.
- The player remains protected while at least one applicable protection source is active.

### REQ-COM-004.4 - Enforce Dash Cooldown

Dash shall have a shared cooldown for grounded and aerial execution.

**Acceptance Criteria:**
- Initial Dash cooldown is 0.350 seconds.
- Grounded and aerial Dash share the same cooldown.
- Executing either type of Dash starts the shared cooldown.
- Landing does not reset or bypass the cooldown.
- Root Bounce does not reset or modify Dash cooldown.

### REQ-COM-004.5 - Detect Perfect Dodge

The system shall identify successful Perfect Dodge events.

**Acceptance Criteria:**
- A Perfect Dodge occurs when the player avoids an eligible enemy attack or projectile within an initial configurable window of 0.100 seconds before its expected impact.
- Avoiding an attack outside this window does not count as a Perfect Dodge.
- Each avoided attack can trigger only one Perfect Dodge event.
- A Perfect Dodge requires the attack to be successfully avoided; merely executing Dash is insufficient.
- Perfect Dodge detection is independent of the Dash invulnerability duration.

### REQ-COM-004.6 - Reward Perfect Dodge

A successful Perfect Dodge shall provide combat rewards and feedback.

**Acceptance Criteria:**
- A successful Perfect Dodge triggers an initial slow-motion effect lasting 0.150 seconds.
- A successful Perfect Dodge grants 10 Rage points.
- The Rage reward is granted only once per avoidance event.
- Perfect Dodge rewards cannot be granted while Rage Mode is active.

### REQ-COM-004.7 - Cancel Eligible Attack Recovery

Dash shall be able to cancel permitted attack Recovery states.

**Acceptance Criteria:**
- Dash can cancel the first and second Root Attack Combo Recovery states.
- Dash can cancel Root Bounce Recovery.
- Dash cannot cancel the third Root Attack Combo Recovery.
- Dash cancellation follows the normal Dash cooldown and availability restrictions.
- If Jump and Dash are requested simultaneously during an eligible Recovery state, Dash takes priority.
- Cancelling an attack Recovery does not bypass Dash restrictions or cooldown.

### REQ-COM-004.8 - Restrict Dash During Disabled States

Dash shall not execute while the player is unable to perform normal combat actions.

**Acceptance Criteria:**
- Dash cannot execute while the player is Dead.
- Dash cannot execute while the player is Stunned.
- Dash cannot execute during Rage Transformation.
- Dash cannot execute during Rage Exit.
- A buffered Dash input is discarded if the player enters one of these states before the input can execute.

### REQ-COM-004.9 - Configure Dash Parameters

Dash and Perfect Dodge parameters shall be configurable.

**Acceptance Criteria:**
- Dash duration, movement speed, distance, invulnerability duration and cooldown are configurable.
- Perfect Dodge detection window and slow-motion duration are configurable.
- Parameter changes do not require modifications to the core Dash or Perfect Dodge logic.