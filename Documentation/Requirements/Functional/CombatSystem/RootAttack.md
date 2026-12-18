# Root Attack - Functional Requirements

**Document:** `RootAttack.md`  
**Requirement ID:** `REQ-COM-001`

## REQ-COM-001 - Root Attack

### REQ-COM-001.1 - Perform Root Attack

The player shall be able to perform a Root Attack using the configured attack input.

**Acceptance Criteria:**
- The player can perform Root Attack while grounded or airborne.
- Root Attack supports forward and upward directions, as well as downward attacks while airborne.
- A downward Root Attack while airborne shall prioritize Root Bounce behavior.
- Root Bounce shall reuse the Root Attack execution structure while applying its specialized interaction rules.
- The attack direction shall follow the player's orientation and the configured attack input.
- Root Attack shall not allow unrestricted free aiming.

### REQ-COM-001.2 - Attack Execution States

The Root Attack shall follow three sequential states: Startup, Active and Recovery.

**Acceptance Criteria:**
- Startup duration is configurable, initially 0.067 seconds.
- Active duration is configurable, initially 0.067 seconds.
- Recovery duration is configurable, initially 0.167 seconds.
- The attack transitions sequentially through Startup, Active and Recovery.
- The attack cannot apply damage during Startup or Recovery.
- The attack cannot execute another attack while Recovery is active unless an explicitly permitted cancellation occurs.
- Attack durations shall be independent of rendering frame rate.

### REQ-COM-001.3 - Apply Attack Damage

The Root Attack shall apply its configured damage to valid targets during Active.

**Acceptance Criteria:**
- Damage is applied only during Active.
- Damage values are configurable.
- Targets outside the attack range cannot receive damage.
- Damage is applied according to the target's combat rules.
- Root Bounce applies its own specialized damage rules instead of normal Root Attack damage when its conditions are met.

### REQ-COM-001.4 - Prevent Duplicate Hits

The Root Attack shall prevent unintended repeated damage to the same target during one attack execution.

**Acceptance Criteria:**
- Each target can receive damage only once per attack execution.
- Multiple valid targets can be hit during the same attack execution.
- A new attack execution resets the hit registration.

### REQ-COM-001.5 - Grounded Attack Movement

The Root Attack shall control player movement during grounded attacks.

**Acceptance Criteria:**
- Horizontal movement stops during the configured grounded attack execution.
- A small configurable forward movement may be applied.
- The attack shall not cause unintended Z-axis displacement.

### REQ-COM-001.6 - Airborne Attack Movement

The Root Attack shall preserve the player's horizontal momentum during airborne attacks.

**Acceptance Criteria:**
- Airborne Root Attacks preserve existing horizontal momentum.
- The attack shall not cause unintended Z-axis displacement.
- Root Bounce applies its own configured vertical impulse when a valid target is hit.

### REQ-COM-001.7 - Provide Hit Feedback

The Root Attack shall provide feedback when successfully hitting a valid target.

**Acceptance Criteria:**
- Successful hits trigger the configured Hit Stop.
- Initial Hit Stop duration is 0.050 seconds.
- Knockback is configurable.
- The third combo attack has its own stronger knockback behavior.
- Hit feedback shall not cause unintended repeated target interactions.

### REQ-COM-001.8 - Configure Attack Parameters

The Root Attack shall expose configurable combat parameters.

**Acceptance Criteria:**
- Damage, range, Startup, Active, Recovery, Hit Stop and Knockback can be configured without modifying core attack logic.
- Root Bounce-specific parameters shall be configured separately.

### REQ-COM-001.9 - Register Successful Hit Event

The Root Attack shall register a successful hit event.

**Acceptance Criteria:**
- The event identifies the target and attack execution.
- The event is triggered only when a valid hit is registered.
- Root Bounce shall identify its specialized interaction separately from a normal Root Attack hit.
- The event shall not be triggered more than once for the same target during one attack execution.

# Root Attack Combo - Functional Requirements

**Document:** `RootAttackCombo.md`  
**Requirement ID:** `REQ-COM-002`

## REQ-COM-002 - Root Attack Combo

### REQ-COM-002.1 - Execute Three-Hit Combo

The player shall be able to execute a three-hit Root Attack Combo.

**Acceptance Criteria:**
- The combo consists of three sequential attacks.
- Attacks must execute in the order 1, 2 and 3.
- The player cannot skip combo attacks.
- Completing the third attack resets the combo to its first attack after Recovery ends.
- Root Bounce has priority over the combo when the player performs a downward Root Attack while airborne.
- Executing Root Bounce does not consume or advance the combo sequence.
- The combo sequence shall remain subject to its normal Recovery and cancellation rules.

### REQ-COM-002.2 - Apply Combo Attack Properties

Each combo attack shall have its own configurable combat properties.

**Acceptance Criteria:**
- The first and second attacks are fast attacks.
- The third attack is a heavier attack.
- The third attack deals more damage than the first and second attacks.
- The third attack applies greater Knockback.
- The third attack has a longer Recovery.
- The third attack interrupts basic enemies.
- Heavy enemies resist its Knockback.
- Bosses do not receive significant Knockback by default.

### REQ-COM-002.3 - Attack Input Buffer

The combo shall support buffered attack input.

**Acceptance Criteria:**
- The initial Input Buffer duration is 0.100 seconds.
- An attack input received during an eligible buffer window is stored.
- The buffered attack executes when the next combo attack becomes available.
- Buffered inputs cannot skip combo attacks.
- The third attack does not allow a new combo to begin before its Recovery ends.
- Each buffered input executes at most once.
- Buffered inputs expire after the configured duration.
- Buffered inputs are discarded when the player enters Dead, Stunned, Rage Transformation or Rage Exit.

### REQ-COM-002.4 - Cancel First and Second Attack Recovery

The player shall be able to cancel the Recovery of the first and second combo attacks through permitted actions.

**Acceptance Criteria:**
- Jump can cancel the Recovery of the first and second attacks.
- Dash can cancel the Recovery of the first and second attacks.
- Dash takes priority over Jump if both inputs are received simultaneously during an eligible Recovery.
- Cancellation shall not allow the player to skip combo attacks unintentionally.
- Dash and Jump retain their own availability and cooldown restrictions.

### REQ-COM-002.5 - Restrict Third Attack Recovery Cancellation

The third combo attack shall not allow Recovery cancellation.

**Acceptance Criteria:**
- Jump cannot cancel the third attack Recovery.
- Dash cannot cancel the third attack Recovery.
- No new Root Attack Combo can begin until the third attack Recovery ends.
- Root Bounce remains a separate attack variant and does not consume or advance the combo sequence.

### REQ-COM-002.6 - Apply Enemy-Specific Knockback and Interruption

The combo shall apply the appropriate interruption and Knockback behavior according to enemy type.

**Acceptance Criteria:**
- The third attack interrupts basic enemies.
- Heavy enemies resist the Knockback applied by the third attack.
- Bosses do not receive significant Knockback by default.
- Enemy-specific reactions shall not bypass their configured combat restrictions.