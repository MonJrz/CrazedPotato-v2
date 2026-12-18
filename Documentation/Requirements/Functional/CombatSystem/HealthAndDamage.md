# Health and Damage - Functional Requirements

**Document:** `HealthAndDamage.md`  
**Requirement ID:** `REQ-COM-005`

## REQ-COM-005 - Health and Damage

### REQ-COM-005.1 - Manage Player Health

The system shall manage the player's current and maximum health.

**Acceptance Criteria:**
- Initial maximum health is 100 HP.
- Player health starts at maximum health.
- Current health cannot exceed maximum health.
- Current health cannot fall below zero.
- Maximum health shall be configurable.
- Health values shall be accessible to other gameplay systems.

### REQ-COM-005.2 - Display Player Health

The system shall display the player's current health.

**Acceptance Criteria:**
- Player health is displayed through a numerical health bar.
- The displayed value updates when health changes.
- The health display accurately represents current and maximum health.

### REQ-COM-005.3 - Apply Enemy Damage

The system shall apply damage when the player receives a valid enemy attack.

**Acceptance Criteria:**
- Initial damage values are:
  - Basic enemy: 10 HP.
  - Heavy enemy: 15 HP.
  - Boss: 30 HP.
- Damage values are configurable per enemy or attack.
- Damage is applied only when the attack successfully hits the player.
- Damage cannot reduce health below zero.
- Applicable invulnerability sources prevent damage from being applied.
- Receiving valid damage interrupts any active Root Attack or Root Bounce execution.
- The attack transitions immediately to a Damage Reaction state.
- The interrupted attack cannot continue its remaining execution states.
- Any pending attack input is discarded.
- The player receives the configured damage knockback.
- Damage Reaction cannot be canceled by Jump, Dash or Attack.
- Inputs received during Damage Reaction are discarded and cannot be buffered for later execution.
- Dead state immediately interrupts Damage Reaction.
- Receiving valid damage during Dash immediately interrupts Dash and triggers Damage Reaction.
- Dash cooldown continues normally after interruption.
- Interrupted Dash availability is not restored.
- If Dash Invulnerability prevents the damage, Dash continues without interruption.
- Receiving valid damage during Root Bounce immediately interrupts its execution and triggers Damage Reaction.
- If the vertical bounce impulse has not yet been applied, it is canceled.
- If the vertical impulse has already been applied, it is not reversed.
- If damage is prevented by an applicable protection source, Root Bounce continues normally.
- The third Root Attack Combo hit is interrupted by valid incoming damage like any other attack.
- The third hit does not provide resistance or immunity to Damage Reaction.
- Initial Damage Reaction duration is 0.25 seconds (15 frames at 60 FPS).
- Damage Reaction duration shall be configurable.
- Player knockback is applied during Damage Reaction.
- The player cannot perform Attack, Jump or Dash during Damage Reaction.
- Damage Reaction ends automatically when its configured duration expires.
- Dead state immediately terminates Damage Reaction.

### REQ-COM-005.4 - Apply Damage Invulnerability

The player shall receive temporary invulnerability after taking damage.

**Acceptance Criteria:**
- Initial damage invulnerability duration is 1 second.
- Visual blinking indicates active damage invulnerability.
- Damage invulnerability prevents subsequent applicable enemy damage while active.
- Damage invulnerability operates independently from Dash invulnerability and Rage Mode immunity.
- Activating Dash invulnerability or Rage Mode immunity does not reset or extend damage invulnerability.
- Receiving damage does not reset or extend other protection sources.
- The player remains protected while at least one applicable protection source is active.

### REQ-COM-005.5 - Apply Player Knockback

The system shall apply configurable knockback when the player receives damage.

**Acceptance Criteria:**
- Player knockback is applied when valid damage is received.
- Knockback strength and direction are configurable.
- Knockback shall be limited to avoid unfairly pushing the player off platforms.
- Knockback movement is restricted to the X and Y axes.
- Knockback behavior shall not bypass active protection or Dead state restrictions.

### REQ-COM-005.6 - Enter Dead State

The player shall enter the Dead state when health reaches zero.

**Acceptance Criteria:**
- The player enters Dead state when current health reaches zero.
- Dead state has priority over all normal gameplay states.
- The player cannot perform normal movement, attacks, Jump or Dash while Dead.
- The player cannot receive additional damage while Dead.
- Active combat actions and Rage Mode are terminated when the player enters Dead state.
- Death during Rage Mode immediately ends Rage Mode.
- Rage Meter is reset to zero upon death during Rage Mode.
- No Rage Mode duration or meter is retained after death.
- The Dead state remains active until the respawn process is completed.

### REQ-COM-005.7 - Respawn Player at Checkpoint

The system shall respawn the player at the last activated checkpoint after death.

**Acceptance Criteria:**
- The player respawns at the last activated checkpoint.
- Player health is restored to maximum health.
- Normal player control resumes after respawn.
- The player does not retain Rage Mode after respawning.
- Rage Meter is zero after death during Rage Mode.
- Death does not remove accumulated XP, currency, collected items or unlocked progression.
- Previously completed activities remain completed.
- Previously activated checkpoints remain activated.
- If no checkpoint has been activated, the player respawns at the level's starting spawn point.

### REQ-COM-005.8 - Preserve Progression After Death

The system shall preserve eligible progression data when the player dies.

**Acceptance Criteria:**
- Accumulated XP is preserved.
- Currency is preserved.
- Collected permanent items and unlocked progression are preserved.
- Completed activities remain completed.
- Checkpoint activation persists.
- Death does not apply additional progression penalties.