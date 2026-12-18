# Root Attack - Test Cases

## 1. General Information

| Field | Description |
|---|---|
| Test Suite ID | TS-COM-001 |
| Feature | Root Attack |
| Related Requirement | REQ-COM-001 |

## 2. Test Cases

### TC-COM-001 - Perform Grounded Root Attack

**Preconditions:**
- Player is grounded.
- Attack input is configured.

**Steps:**
1. Press the attack input.
2. Observe the player's attack execution.

**Expected Result:**
- The player performs a forward Root Attack.
- The attack follows the expected execution states.

### TC-COM-002 - Perform Airborne Root Attack

**Preconditions:**
- Player is airborne.

**Steps:**
1. Press the attack input.
2. Observe the attack execution.

**Expected Result:**
- The player performs a forward Root Attack while airborne.

### TC-COM-003 - Verify Attack Execution States

**Steps:**
1. Initiate Root Attack.
2. Observe Startup, Active and Recovery.
3. Verify the duration of each state.

**Expected Result:**
- All three states execute in the correct order.
- Each state respects its configured duration.

### TC-COM-004 - Prevent Damage During Startup

**Steps:**
1. Position an enemy within attack range.
2. Initiate Root Attack.
3. Verify enemy health during Startup.

**Expected Result:**
- The enemy receives no damage during Startup.

### TC-COM-005 - Apply Damage During Active Frames

**Steps:**
1. Position an enemy within attack range.
2. Initiate Root Attack.
3. Verify enemy health during Active frames.

**Expected Result:**
- The enemy receives the configured damage during Active frames.

### TC-COM-006 - Prevent Damage During Recovery

**Steps:**
1. Initiate Root Attack.
2. Wait until Recovery.
3. Position or maintain an enemy within the attack area.

**Expected Result:**
- The enemy receives no damage during Recovery.

### TC-COM-007 - Prevent Duplicate Hits

**Steps:**
1. Position one enemy within attack range.
2. Perform one Root Attack.
3. Keep the enemy inside the attack area during Active frames.

**Expected Result:**
- The enemy receives damage only once during that attack execution.

### TC-COM-008 - Damage Multiple Enemies

**Steps:**
1. Position two enemies within attack range.
2. Perform one Root Attack.

**Expected Result:**
- Both enemies receive damage.
- Each enemy is damaged only once.

### TC-COM-009 - Verify Attack Range

**Steps:**
1. Position an enemy within the configured attack range.
2. Perform Root Attack.
3. Reset the scenario.
4. Position an enemy just outside the configured attack range.
5. Perform Root Attack again.

**Expected Result:**
- The enemy inside range receives damage.
- The enemy outside range receives no damage.

### TC-COM-010 - Verify Attack Input Buffer

**Steps:**
1. Perform Root Attack.
2. Press attack within the configured buffer window.
3. Observe whether the buffered input is processed.

**Expected Result:**
- The buffered input is processed when the next attack becomes available.
- Inputs outside the configured window are discarded.

### TC-COM-011 - Verify Grounded Attack Movement

**Steps:**
1. Ensure the player is grounded.
2. Initiate Root Attack while moving horizontally.
3. Observe player movement.

**Expected Result:**
- Normal horizontal movement is restricted during the attack.
- A small forward movement is applied.

### TC-COM-012 - Preserve Airborne Horizontal Momentum

**Steps:**
1. Move horizontally while airborne.
2. Initiate Root Attack.
3. Observe horizontal velocity.

**Expected Result:**
- Horizontal momentum is preserved during the attack.

### TC-COM-013 - Verify Hit Feedback

**Steps:**
1. Position an enemy within attack range.
2. Perform Root Attack.
3. Observe the impact response.

**Expected Result:**
- Hit Stop is applied.
- The enemy receives the configured knockback.

### TC-COM-014 - Verify Successful Hit Event

**Steps:**
1. Subscribe to the Root Attack hit event.
2. Perform Root Attack against a valid enemy.
3. Observe the event notification.

**Expected Result:**
- The event is emitted after a successful hit.
- The event identifies the affected enemy and attack execution.
- No event is emitted when the attack does not hit an enemy.

# Combat System - Test Cases

## TC-COM-015 - Execute Three-Hit Combo in Sequence

**Preconditions:**
- The player is in a state that allows combat actions.
- The Root Attack Combo is available.
- No enemies or other objects interfere with the test.

**Steps:**
1. Press the Attack input to execute the first attack.
2. Press the Attack input again when the next combo attack becomes available.
3. Press the Attack input again when the third combo attack becomes available.
4. Observe the execution order and attack states.

**Expected Result:**
- The three attacks execute in the correct order: first, second and third.
- Each attack follows its configured Startup, Active and Recovery states.
- Only one combo attack executes at a time.
- The combo cannot skip an attack.

## TC-COM-016 - Prevent Skipping Combo Attacks

**Preconditions:**
- The player is in a state that allows combat actions.
- The Root Attack Combo is available.

**Steps:**
1. Execute the first attack.
2. Attempt to execute the third attack without completing the second attack.
3. Observe the combo sequence.

**Expected Result:**
- The third attack does not execute before the second attack.
- The combo sequence remains in the correct order.
- No combo step is skipped.

## TC-COM-017 - Verify Third Attack Properties

**Preconditions:**
- The player is in a state that allows combat actions.
- The Root Attack Combo parameters are configured with distinct values for each attack.
- A valid enemy is available as a target.

**Steps:**
1. Execute the first attack against the enemy.
2. Record the damage and Knockback applied.
3. Repeat the test using the second attack.
4. Repeat the test using the third attack.
5. Compare the Recovery durations of all three attacks.

**Expected Result:**
- The third attack deals more damage than the first and second attacks.
- The third attack applies greater Knockback than the first and second attacks.
- The third attack has a longer Recovery duration than the first and second attacks.

## TC-COM-018 - Execute Buffered Attack Input

**Preconditions:**
- The player is in a state that allows combat actions.
- The Root Attack Combo is available.
- The input buffer duration is configured to 0.100 seconds.

**Steps:**
1. Execute the first attack.
2. Press the Attack input within the configured buffer window, before the second attack becomes available.
3. Observe the transition from the first attack to the second attack.
4. Repeat the procedure to verify the transition from the second attack to the third attack.

**Expected Result:**
- The input is registered within the buffer window.
- The next combo attack executes as soon as it becomes available.
- The combo sequence is maintained without skipping attacks.

## TC-COM-019 - Reject Input Outside Buffer Window

**Preconditions:**
- The player is in a state that allows combat actions.
- The Root Attack Combo is available.
- The input buffer duration is configured to 0.100 seconds.

**Steps:**
1. Execute the first attack.
2. Press the Attack input before the next attack becomes available, but outside the configured buffer window.
3. Wait until the next attack becomes available.
4. Observe whether the next attack executes automatically.

**Expected Result:**
- The input is not registered.
- The next attack does not execute automatically.
- A new Attack input is required to continue the combo.

## TC-COM-020 - Cancel First Attack Recovery

**Preconditions:**
- The player is in a state that allows combat actions.
- The Root Attack Combo is available.
- Jump and Dash are available for execution.

**Steps:**
1. Execute the first attack.
2. During its Recovery state, press the Jump input.
3. Verify whether the Recovery state is interrupted.
4. Repeat the test, using Dash instead of Jump.

**Expected Result:**
- Jump interrupts the first attack's Recovery state.
- Dash interrupts the first attack's Recovery state.
- The corresponding action executes successfully, subject to its own gameplay restrictions.

## TC-COM-021 - Cancel Second Attack Recovery

**Preconditions:**
- The player is in a state that allows combat actions.
- The Root Attack Combo is available.
- Jump and Dash are available for execution.

**Steps:**
1. Execute the first attack.
2. Execute the second attack.
3. During the second attack's Recovery state, press the Jump input.
4. Verify whether the Recovery state is interrupted.
5. Repeat the test, using Dash instead of Jump.

**Expected Result:**
- Jump interrupts the second attack's Recovery state.
- Dash interrupts the second attack's Recovery state.
- The corresponding action executes successfully, subject to its own gameplay restrictions.

## TC-COM-022 - Prevent Third Attack Recovery Cancellation

**Preconditions:**
- The player is in a state that allows combat actions.
- The Root Attack Combo is available.
- Jump and Dash are available for execution.

**Steps:**
1. Execute the first and second attacks.
2. Execute the third attack.
3. During the third attack's Recovery state, press the Jump input.
4. Observe whether the Recovery state is interrupted.
5. Repeat the test, using Dash instead of Jump.

**Expected Result:**
- Jump does not interrupt the third attack's Recovery state.
- Dash does not interrupt the third attack's Recovery state.
- The third attack completes its configured Recovery duration.

## TC-COM-023 - Prevent New Combo During Third Attack Recovery

**Preconditions:**
- The player is in a state that allows combat actions.
- The Root Attack Combo is available.
- The input buffer is configured.

**Steps:**
1. Execute the first, second and third attacks.
2. During the third attack's Recovery state, press the Attack input.
3. Continue attempting to attack before Recovery ends.
4. Observe whether a new combo begins.

**Expected Result:**
- No new combo begins during the third attack's Recovery state.
- Attack inputs do not bypass the Recovery restriction.
- The player can start a new combo only after the third attack's Recovery state ends.

## TC-COM-024 - Verify Enemy-Specific Knockback and Interruption

**Preconditions:**
- The player is in a state that allows combat actions.
- A basic enemy, a heavy enemy and a boss are available.
- All targets are in a state where they can receive the third attack.

**Steps:**
1. Execute the third Root Attack against the basic enemy.
2. Observe the enemy's interruption and Knockback response.
3. Repeat the attack against the heavy enemy.
4. Observe the enemy's Knockback response.
5. Repeat the attack against the boss.
6. Observe the boss's Knockback response.

**Expected Result:**
- The basic enemy is interrupted by the third attack.
- The heavy enemy resists Knockback.
- The boss does not receive significant Knockback by default.
- Each enemy responds according to its configured resistance and interruption behavior.

## TC-COM-025 - Reset Combo After Third Attack Recovery

**Preconditions:**
- The player is in a state that allows combat actions.
- The Root Attack Combo is available.

**Steps:**
1. Execute the first, second and third attacks.
2. Wait until the third attack's Recovery state ends.
3. Press the Attack input again.
4. Observe which combo attack executes.

**Expected Result:**
- The new combo starts with the first attack.
- The previous combo sequence is reset.
- The player cannot start a new combo before the third attack's Recovery state ends.

## TC-COM-026 - Execute Root Bounce with Downward Root Attack

**Preconditions:**
- The player is airborne.
- The player is in a state that allows Root Attack.
- A downward attack direction is available.

**Steps:**
1. Execute Root Attack in the downward direction.
2. Observe the attack execution.

**Expected Result:**
- Root Bounce is triggered as part of the downward Root Attack.
- No separate input action is required.
- The attack follows the configured Root Attack execution states.

## TC-COM-027 - Prevent Root Bounce While Grounded

**Preconditions:**
- The player is grounded.
- The player is in a state that allows Root Attack.

**Steps:**
1. Attempt to execute Root Attack in the downward direction.
2. Observe the attack execution.

**Expected Result:**
- Root Bounce is not triggered while the player is grounded.

## TC-COM-028 - Recognize Enemies with Bounce Tag

**Preconditions:**
- The player is airborne.
- A valid enemy has the `Bounce` tag.
- The enemy is within Root Bounce range.

**Steps:**
1. Execute a downward Root Attack against the enemy.
2. Observe the resulting interaction.

**Expected Result:**
- The enemy is recognized as a valid Root Bounce target.
- The player receives the configured upward impulse.
- The enemy receives reduced damage and Stun.

## TC-COM-029 - Recognize Environmental Objects with Bounce Tag

**Preconditions:**
- The player is airborne.
- An environmental object has the `Bounce` tag.
- The object is within Root Bounce range.

**Steps:**
1. Execute a downward Root Attack against the object.
2. Observe the resulting interaction.

**Expected Result:**
- The object is recognized as a valid Root Bounce target.
- The player receives the configured upward impulse.
- The object does not receive enemy damage or Stun.

## TC-COM-030 - Reject Targets Without Bounce Tag

**Preconditions:**
- The player is airborne.
- An enemy or environmental object without the `Bounce` tag is within Root Bounce range.

**Steps:**
1. Execute a downward Root Attack against the target.
2. Observe the resulting interaction.

**Expected Result:**
- The target does not trigger a Root Bounce interaction.
- The player does not receive an upward impulse from the target.
- No Root Bounce-specific damage or Stun is applied.

## TC-COM-031 - Apply Reduced Damage to Bounce Enemy

**Preconditions:**
- The player is airborne.
- An enemy with the `Bounce` tag is within Root Bounce range.
- Standard Root Attack and Root Bounce damage values are configured.

**Steps:**
1. Record the enemy's current health.
2. Execute a downward Root Attack against the enemy.
3. Record the enemy's health after the attack.
4. Compare the damage with standard Root Attack damage.

**Expected Result:**
- The enemy receives damage.
- The damage is lower than standard Root Attack damage.
- Damage is applied only once during the attack execution.

## TC-COM-032 - Apply Stun to Bounce Enemy

**Preconditions:**
- The player is airborne.
- An enemy with the `Bounce` tag is within Root Bounce range.
- The enemy can receive Stun.

**Steps:**
1. Execute a downward Root Attack against the enemy.
2. Observe the enemy's behavior during the Stun duration.
3. Wait until the configured Stun duration expires.

**Expected Result:**
- The enemy enters the Stun state.
- The enemy cannot perform actions restricted by Stun.
- The enemy recovers when the configured Stun duration expires.

## TC-COM-033 - Verify Vertical Bounce Impulse

**Preconditions:**
- The player is airborne.
- An enemy or environmental object with the `Bounce` tag is within Root Bounce range.
- The player's Double Jump availability is known.

**Steps:**
1. Record the player's vertical velocity and remaining Double Jump availability.
2. Execute a downward Root Attack against the valid target.
3. Observe the player's vertical movement.
4. Verify the remaining Double Jump availability.

**Expected Result:**
- The player receives an upward vertical impulse.
- The player's vertical velocity increases.
- The Double Jump availability remains unchanged.

## TC-COM-034 - Prevent Bounce Impulse When Hitting Ground

**Preconditions:**
- The player is airborne.
- A valid ground surface is below the player.
- No enemy or object with the `Bounce` tag is within Root Bounce range.

**Steps:**
1. Record the player's vertical velocity.
2. Execute a downward Root Attack toward the ground.
3. Observe the player's vertical movement after ground contact.

**Expected Result:**
- No Root Bounce impulse is applied.
- Normal ground collision and movement behavior remain unaffected.

## TC-COM-035 - Prevent Duplicate Root Bounce Interactions

**Preconditions:**
- The player is airborne.
- An enemy or environmental object with the `Bounce` tag is within Root Bounce range.
- The target remains within the attack hitbox during the Active state.

**Steps:**
1. Execute a downward Root Attack against the target.
2. Maintain the overlap between the attack hitbox and target during the Active state.
3. Observe the number of Root Bounce interactions.

**Expected Result:**
- The target triggers only one Root Bounce interaction per attack execution.
- The player receives only one upward impulse from that target.

## TC-COM-036 - Verify Root Bounce Parameter Configuration

**Preconditions:**
- Root Bounce parameters are accessible through their configuration asset.
- Test values are configured for damage, Stun duration and vertical impulse.

**Steps:**
1. Modify the Root Bounce damage value.
2. Modify the Stun duration.
3. Modify the vertical impulse.
4. Execute a downward Root Attack against an enemy with the `Bounce` tag.
5. Observe the resulting damage, Stun duration and player impulse.

**Expected Result:**
- Root Bounce uses the configured damage value.
- Root Bounce uses the configured Stun duration.
- Root Bounce uses the configured vertical impulse.
- Parameter changes do not require script modifications.

## TC-COM-037 - Execute Grounded Dash

**Preconditions:**
- The player is grounded.
- Dash is available.
- No gameplay restriction prevents Dash execution.

**Steps:**
1. Record the player's initial position.
2. Execute Dash.
3. Observe the player's movement during Dash.

**Expected Result:**
- Dash executes successfully.
- The player moves according to the configured Dash parameters.
- The player does not move unintentionally along the Z-axis.

## TC-COM-038 - Execute Airborne Dash

**Preconditions:**
- The player is airborne.
- Aerial Dash is available.
- No gameplay restriction prevents Dash execution.

**Steps:**
1. Record the player's initial position.
2. Execute Dash.
3. Observe the player's movement during Dash.

**Expected Result:**
- Dash executes successfully while airborne.
- The player moves according to the configured Dash parameters.
- The player does not move unintentionally along the Z-axis.

## TC-COM-039 - Prevent Multiple Aerial Dashes Before Landing

**Preconditions:**
- The player is airborne.
- Aerial Dash is available.

**Steps:**
1. Execute Dash while airborne.
2. Wait until Dash finishes.
3. Attempt to execute Dash again before landing.
4. Observe whether the second Dash executes.

**Expected Result:**
- The first aerial Dash executes successfully.
- The second aerial Dash does not execute.
- Aerial Dash remains unavailable until the player lands.

## TC-COM-040 - Restore Aerial Dash After Landing

**Preconditions:**
- The player has already used the available aerial Dash.

**Steps:**
1. Allow the player to land on a valid ground surface.
2. Verify that the player is grounded.
3. Jump again.
4. Execute Dash while airborne.

**Expected Result:**
- Landing restores aerial Dash availability.
- The player can execute another aerial Dash after jumping.

## TC-COM-041 - Verify Dash Invulnerability

**Preconditions:**
- Dash is available.
- An enemy or projectile capable of damaging the player is available.
- Dash invulnerability duration is configured.

**Steps:**
1. Execute Dash.
2. Cause an enemy attack or projectile to hit the player during the invulnerability period.
3. Observe the player's health.
4. Repeat the test with an attack occurring after the invulnerability period but before Dash ends.

**Expected Result:**
- The player does not receive damage during the invulnerability period.
- The player can receive damage after the invulnerability period ends, even if Dash is still active.

## TC-COM-042 - Prevent Dash During Cooldown

**Preconditions:**
- Dash is available.
- Dash cooldown is configured.

**Steps:**
1. Execute Dash.
2. Attempt to execute another Dash before the cooldown expires.
3. Wait until the cooldown expires.
4. Attempt to execute Dash again.

**Expected Result:**
- Dash cannot execute while its cooldown is active.
- Dash becomes available again after the cooldown expires, provided all other execution restrictions are satisfied.

## TC-COM-043 - Verify Perfect Dodge Within Detection Window

**Preconditions:**
- The player can execute Dash.
- An enemy attack with a defined impact moment is available.
- Perfect Dodge detection window is configured.

**Steps:**
1. Allow the enemy to initiate its attack.
2. Execute Dash within the configured Perfect Dodge detection window.
3. Successfully avoid the incoming attack.
4. Observe whether Perfect Dodge is recognized.

**Expected Result:**
- The attack is successfully avoided.
- Perfect Dodge is recognized.
- The configured Perfect Dodge rewards are triggered.

## TC-COM-044 - Prevent Perfect Dodge Outside Detection Window

**Preconditions:**
- The player can execute Dash.
- An enemy attack with a defined impact moment is available.
- Perfect Dodge detection window is configured.

**Steps:**
1. Allow the enemy to initiate its attack.
2. Execute Dash outside the configured Perfect Dodge detection window.
3. Successfully avoid the incoming attack.
4. Observe whether Perfect Dodge is recognized.

**Expected Result:**
- The attack is successfully avoided.
- Perfect Dodge is not recognized.
- No Perfect Dodge rewards are granted.

## TC-COM-045 - Apply Perfect Dodge Slow Motion

**Preconditions:**
- The player can execute Dash.
- An eligible enemy attack is available.
- Perfect Dodge detection window is configured.

**Steps:**
1. Execute Dash within the Perfect Dodge detection window.
2. Successfully avoid the incoming attack.
3. Observe the game's time progression.
4. Verify the duration of the slow-motion effect.

**Expected Result:**
- A successful Perfect Dodge triggers slow motion.
- The slow-motion effect lasts for the configured duration.
- Normal game speed resumes after the effect ends.

## TC-COM-046 - Grant Rage After Perfect Dodge

**Preconditions:**
- The Rage Meter is below its maximum value.
- The player can execute Dash.
- An eligible enemy attack is available.

**Steps:**
1. Record the current Rage Meter value.
2. Execute Dash within the Perfect Dodge detection window.
3. Successfully avoid the incoming attack.
4. Record the Rage Meter value after the Perfect Dodge.

**Expected Result:**
- The Rage Meter increases by 10 points.
- The reward is granted only once for the successful Perfect Dodge.

## TC-COM-047 - Verify Perfect Dodge Parameter Configuration

**Preconditions:**
- Perfect Dodge parameters are accessible through their configuration asset.
- Test values are configured for detection window, slow-motion duration and Rage reward.

**Steps:**
1. Modify the Perfect Dodge detection window.
2. Modify the slow-motion duration.
3. Modify the Rage reward.
4. Perform a Perfect Dodge.
5. Observe the detection behavior and resulting rewards.

**Expected Result:**
- Perfect Dodge uses the configured detection window.
- Slow motion uses the configured duration.
- The Rage Meter receives the configured reward.
- Parameter changes do not require script modifications.
## TC-COM-048 - Initialize Player Health

**Preconditions:**
- The game is initialized.
- The player has the default health configuration.

**Steps:**
1. Start the game.
2. Inspect the player's current health.
3. Inspect the player's maximum health.

**Expected Result:**
- The player's maximum health is initialized to 100 HP.
- The player's current health is initialized to 100 HP.

## TC-COM-049 - Display Current Player Health

**Preconditions:**
- The player is initialized.
- The health bar is visible.

**Steps:**
1. Observe the health bar and numerical health value.
2. Cause the player to receive damage.
3. Observe the health bar and numerical value again.

**Expected Result:**
- The health bar represents the player's current health.
- The numerical value displays the correct current health.
- Both indicators update when the player's health changes.

## TC-COM-050 - Apply Basic Enemy Damage

**Preconditions:**
- The player has 100 HP.
- A basic enemy with its default damage configuration is available.
- The player is not invulnerable.

**Steps:**
1. Allow the basic enemy to hit the player.
2. Inspect the player's current health.

**Expected Result:**
- The player receives 10 HP of damage.
- The player's current health becomes 90 HP.

## TC-COM-051 - Apply Heavy Enemy Damage

**Preconditions:**
- The player has 100 HP.
- A heavy enemy with its default damage configuration is available.
- The player is not invulnerable.

**Steps:**
1. Allow the heavy enemy to hit the player.
2. Inspect the player's current health.

**Expected Result:**
- The player receives 15 HP of damage.
- The player's current health becomes 85 HP.

## TC-COM-052 - Apply Boss Damage

**Preconditions:**
- The player has 100 HP.
- A boss with its default damage configuration is available.
- The player is not invulnerable.

**Steps:**
1. Allow the boss to hit the player.
2. Inspect the player's current health.

**Expected Result:**
- The player receives 30 HP of damage.
- The player's current health becomes 70 HP.

## TC-COM-053 - Prevent Damage During Invulnerability

**Preconditions:**
- The player has sufficient health.
- An enemy capable of dealing damage is available.
- The player is not initially invulnerable.

**Steps:**
1. Allow the enemy to hit the player.
2. Record the player's health after the first hit.
3. Cause the enemy to hit the player again before the invulnerability period expires.
4. Inspect the player's health.

**Expected Result:**
- The first hit applies damage.
- The second hit does not apply additional damage during invulnerability.
- The player's health remains unchanged after the second hit.

## TC-COM-054 - End Damage Invulnerability After Configured Duration

**Preconditions:**
- The player has sufficient health.
- An enemy capable of dealing damage is available.
- Damage invulnerability duration is configured to 1.0 second.

**Steps:**
1. Allow the enemy to hit the player.
2. Wait until the configured invulnerability duration expires.
3. Allow the enemy to hit the player again.
4. Inspect the player's health.

**Expected Result:**
- The player is invulnerable during the configured duration.
- The player can receive damage again after invulnerability expires.

## TC-COM-055 - Verify Damage Invulnerability Visual Feedback

**Preconditions:**
- The player is visible.
- Damage invulnerability is enabled.

**Steps:**
1. Allow an enemy to hit the player.
2. Observe the player's visual appearance during invulnerability.
3. Wait until invulnerability expires.

**Expected Result:**
- The player blinks during the invulnerability period.
- The normal visual appearance returns when invulnerability expires.

## TC-COM-056 - Apply Player Knockback After Damage

**Preconditions:**
- The player is not invulnerable.
- An enemy capable of dealing damage is available.
- The player is positioned on a sufficiently wide platform.

**Steps:**
1. Record the player's initial position.
2. Allow the enemy to hit the player.
3. Observe the player's displacement and direction.
4. Inspect the player's movement along the Z-axis.

**Expected Result:**
- The player receives the configured Knockback.
- Knockback follows the configured direction.
- The player does not move unintentionally along the Z-axis.
- Knockback does not cause unintended displacement that makes the player fall from the platform.

## TC-COM-057 - Prevent Player Health from Exceeding Maximum Health

**Preconditions:**
- The player's maximum health is configured.
- A health modification source capable of increasing health is available.

**Steps:**
1. Set the player's current health to its maximum value.
2. Apply a health increase.
3. Inspect the player's current health.

**Expected Result:**
- The player's current health does not exceed maximum health.

## TC-COM-058 - Prevent Player Health from Falling Below Zero

**Preconditions:**
- The player has low remaining health.
- An enemy capable of dealing lethal damage is available.
- The player is not invulnerable.

**Steps:**
1. Allow the enemy to deal damage greater than or equal to the player's remaining health.
2. Inspect the player's current health.

**Expected Result:**
- The player's health reaches zero.
- The player's health does not become negative.

## TC-COM-059 - Enter Dead State When Health Reaches Zero

**Preconditions:**
- The player is alive.
- The player has low remaining health.
- An enemy capable of dealing lethal damage is available.

**Steps:**
1. Allow the enemy to deal lethal damage to the player.
2. Observe the player's state.
3. Attempt to execute Root Attack, Jump and Dash.

**Expected Result:**
- The player enters the Dead state.
- Normal combat actions cannot be executed while the player is Dead.
- Additional damage does not affect the player.

## TC-COM-060 - Maintain Independent Invulnerability States

**Preconditions:**
- The player can receive damage.
- Dash and Rage Mode are available.
- All invulnerability durations are configured.

**Steps:**
1. Execute Dash and record its invulnerability duration.
2. Receive damage after Dash invulnerability ends.
3. Activate Rage Mode when available.
4. Observe each protection state and its remaining duration.
5. Verify that activating one protection does not reset or extend another protection's duration.

**Expected Result:**
- Damage invulnerability operates independently from Dash invulnerability and Rage Mode immunity.
- Activating or receiving one type of protection does not reset or extend another type.
- Each protection ends according to its own configured duration.

## TC-COM-061 - Respawn at Last Activated Checkpoint

**Preconditions:**
- At least one checkpoint has been activated.
- The player is alive.
- An enemy capable of dealing lethal damage is available.

**Steps:**
1. Activate a checkpoint.
2. Move away from the checkpoint.
3. Allow an enemy to deal lethal damage to the player.
4. Wait for the respawn process to complete.
5. Inspect the player's position, health and gameplay state.

**Expected Result:**
- The player respawns at the last activated checkpoint.
- The player's health is restored to maximum health.
- The player returns to a state that allows normal gameplay.
- The player can resume movement and combat.

## TC-COM-062 - Preserve Progression After Death

**Preconditions:**
- The player has activated a checkpoint.
- The player has earned XP and currency.
- The player has collected at least one progression reward.
- An enemy capable of dealing lethal damage is available.

**Steps:**
1. Record the player's current XP and currency.
2. Record the collected progression rewards.
3. Allow an enemy to deal lethal damage to the player.
4. Wait for the respawn process to complete.
5. Inspect the player's XP, currency and progression rewards.

**Expected Result:**
- The player's XP remains unchanged.
- The player's currency remains unchanged.
- Previously collected progression rewards are retained.
- No progression penalty is applied because of death.

## Rage System

### TC-COM-063 - Initialize Rage Meter
**Preconditions:**
- The player has spawned in the level.

**Steps:**
1. Start the game.
2. Inspect the Rage Meter.

**Expected Result:**
- The Rage Meter starts at 0.
- The displayed value is within the range of 0–100.

### TC-COM-064 - Grant Rage After Successful Root Attack
**Preconditions:**
- The Rage Meter is below 100.
- A valid enemy is within Root Attack range.

**Steps:**
1. Perform a successful Root Attack.
2. Inspect the Rage Meter.

**Expected Result:**
- The player gains 3 Rage.

### TC-COM-065 - Grant Rage Only Once Per Root Attack Execution
**Preconditions:**
- Multiple enemies are within the same Root Attack range.
- The Rage Meter is below 100.

**Steps:**
1. Perform one Root Attack that hits multiple enemies.
2. Inspect the Rage Meter.

**Expected Result:**
- The player gains only 3 Rage, regardless of the number of enemies hit.

### TC-COM-066 - Grant Combo Completion Bonus
**Preconditions:**
- The Rage Meter is below 100.
- A valid enemy is available.

**Steps:**
1. Successfully execute the first Root Attack.
2. Successfully execute the second Root Attack.
3. Successfully execute the third Root Attack.
4. Inspect the Rage Meter.

**Expected Result:**
- Each successful attack grants 3 Rage.
- Completing the three-hit combo grants an additional 5 Rage.
- The total gain is 14 Rage.

### TC-COM-067 - Grant Rage After Successful Root Bounce
**Preconditions:**
- The Rage Meter is below 100.
- A valid enemy or object with the `Bounce` tag is available.

**Steps:**
1. Perform a successful Root Bounce.
2. Inspect the Rage Meter.

**Expected Result:**
- The player gains 8 Rage.

### TC-COM-068 - Grant Rage After Perfect Dodge
**Preconditions:**
- The Rage Meter is below 100.
- An eligible enemy attack is available.

**Steps:**
1. Successfully perform a Perfect Dodge.
2. Inspect the Rage Meter.

**Expected Result:**
- The player gains 10 Rage.

### TC-COM-069 - Prevent Rage Gain When Receiving Damage
**Preconditions:**
- The Rage Meter is below 100.
- A valid enemy attack can damage the player.

**Steps:**
1. Allow the enemy attack to hit the player.
2. Inspect the Rage Meter.

**Expected Result:**
- The player receives the configured damage.
- The Rage Meter does not increase.

### TC-COM-070 - Prevent Passive Rage Depletion
**Preconditions:**
- The Rage Meter contains a value greater than 0 and below 100.
- Rage Mode is inactive.

**Steps:**
1. Record the current Rage value.
2. Wait for a period of time without performing actions that generate Rage.
3. Inspect the Rage Meter.

**Expected Result:**
- The Rage value remains unchanged.

### TC-COM-071 - Prevent Rage Activation Below Maximum
**Preconditions:**
- The Rage Meter is below 100.

**Steps:**
1. Attempt to activate Rage Mode.

**Expected Result:**
- Rage Mode does not activate.
- The Rage Meter remains unchanged.

### TC-COM-072 - Activate Rage Mode at Maximum Rage
**Preconditions:**
- The Rage Meter is at 100.
- There is sufficient physical space for the transformation.

**Steps:**
1. Activate Rage Mode.

**Expected Result:**
- Rage Mode activates.
- The Rage Meter is consumed.
- The player begins the transformation.

### TC-COM-073 - Prevent Rage Activation Without Sufficient Space
**Preconditions:**
- The Rage Meter is at 100.
- The player is in an area where the enlarged character cannot fit.

**Steps:**
1. Attempt to activate Rage Mode.

**Expected Result:**
- Rage Mode does not activate.
- The Rage Meter remains at 100.
- The player does not overlap blocking geometry.

### TC-COM-074 - Verify Rage Mode Transformation Scale
**Preconditions:**
- Rage Mode can be activated.

**Steps:**
1. Activate Rage Mode.
2. Inspect the player's scale after transformation.

**Expected Result:**
- The player's scale reaches 1.8 times its normal scale.

### TC-COM-075 - Verify Rage Mode Damage Multiplier
**Preconditions:**
- A basic enemy and a boss are available.
- Rage Mode can be activated.
- Enemy health and damage values can be inspected.

**Steps:**
1. Record the damage dealt by a normal Root Attack against a basic enemy.
2. Activate Rage Mode.
3. Perform the same Root Attack against an equivalent basic enemy.
4. Compare the damage values.
5. Repeat the comparison against a boss.

**Expected Result:**
- Rage Mode applies a damage multiplier of 1.5.
- Basic enemies can be defeated by Rage Mode attacks when their remaining health is within the increased attack damage.
- Bosses are not automatically defeated by Rage Mode and continue to follow their combat and health rules.

### TC-COM-076 - Verify Rage Mode Attack Range
**Preconditions:**
- Rage Mode can be activated.
- A test enemy is available at a measurable distance.

**Steps:**
1. Record the normal Root Attack range.
2. Activate Rage Mode.
3. Measure the Root Attack range again.

**Expected Result:**
- Attack range increases to 1.25 times its normal value.

### TC-COM-077 - Verify Rage Mode Damage Immunity
**Preconditions:**
- Rage Mode is active.
- An enemy capable of damaging the player is available.

**Steps:**
1. Allow the enemy to attack the player.
2. Inspect the player's health.

**Expected Result:**
- The player receives no damage.
- Player health remains unchanged.

### TC-COM-078 - Verify Rage Mode Projectile Immunity
**Preconditions:**
- Rage Mode is active.
- An enemy projectile can hit the player.

**Steps:**
1. Allow the projectile to hit the player.
2. Inspect the player's health.

**Expected Result:**
- The projectile does not damage the player.
- Player health remains unchanged.

### TC-COM-079 - Verify Rage Mode Environmental Hazard Immunity
**Preconditions:**
- Rage Mode is active.
- A damaging environmental hazard is available.

**Steps:**
1. Expose the player to the environmental hazard.
2. Inspect the player's health.

**Expected Result:**
- The hazard does not damage the player.
- Player health remains unchanged.

### TC-COM-080 - Verify Void Death During Rage Mode
**Preconditions:**
- Rage Mode is active.
- A void area is accessible.

**Steps:**
1. Move the player into the void.

**Expected Result:**
- The player dies.
- Rage Mode does not prevent void death.

### TC-COM-081 - Verify Physical Collision During Rage Mode
**Preconditions:**
- Rage Mode is active.
- A passage is narrower than the enlarged player's dimensions.

**Steps:**
1. Attempt to move through the passage.

**Expected Result:**
- The enlarged player is physically blocked.
- Damage immunity does not allow the player to pass through blocking geometry.

### TC-COM-082 - Verify Double Jump During Rage Mode
**Preconditions:**
- Rage Mode is active.
- The player is grounded.

**Steps:**
1. Perform the initial jump.
2. Perform the additional jump while airborne.
3. Attempt a third jump before landing.

**Expected Result:**
- The player can perform two jumps.
- The player cannot perform a third jump before landing.

### TC-COM-083 - Verify Reduced Jump Height During Rage Mode
**Preconditions:**
- Normal jump height and Rage Mode jump height can be measured.

**Steps:**
1. Measure the player's normal jump height.
2. Activate Rage Mode.
3. Measure the player's jump height again.

**Expected Result:**
- Rage Mode jump height is approximately 70% of normal jump height.

### TC-COM-084 - Verify Rage Meter Depletion
**Preconditions:**
- Rage Mode can be activated.
- The Rage Meter is at 100.

**Steps:**
1. Activate Rage Mode.
2. Observe the Rage Meter throughout the transformation's active duration.

**Expected Result:**
- The Rage Meter decreases linearly.
- The meter reaches 0 after approximately 6 seconds of active Rage Mode.

### TC-COM-085 - Verify Rage Mode Exit Transition
**Preconditions:**
- Rage Mode is active.

**Steps:**
1. Allow the Rage Meter to reach 0.
2. Observe the player's scale during the exit transition.

**Expected Result:**
- The player gradually returns to normal scale.
- The exit transition lasts approximately 1 second.

### TC-COM-086 - Maintain Immunity During Rage Mode Exit
**Preconditions:**
- Rage Mode is about to end.
- An enemy or environmental hazard can damage the player.

**Steps:**
1. Allow the Rage Meter to reach 0.
2. Expose the player to damage during the exit transition.
3. Inspect the player's health.
4. Repeat after the exit transition ends.

**Expected Result:**
- The player remains immune during the exit transition.
- Normal damage vulnerability resumes after the transition ends.

### TC-COM-087 - Prevent Rage Activation During Exit Transition
**Preconditions:**
- The player has sufficient Rage to activate Rage Mode again after the current activation ends, through a controlled test setup.
- The player is currently in the Rage Mode exit transition.

**Steps:**
1. Attempt to activate Rage Mode during the exit transition.

**Expected Result:**
- Rage Mode cannot be activated during the exit transition.

# Boss Combat - Test Cases

### TC-COM-088 - Verify Boss Shield Phase
**Preconditions:**
- A boss with a configured shield phase is available.
- The boss encounter can be started.

**Steps:**
1. Start the boss encounter.
2. Progress through the encounter until the shield phase is activated.
3. Inspect the boss shield state.

**Expected Result:**
- The boss enters its configured shield phase.
- The shield is active and its state is correctly registered.

### TC-COM-089 - Verify Rage Damage Reduction Against Shielded Boss
**Preconditions:**
- A boss is in its shield phase.
- Rage Mode can be activated.
- Boss health and incoming damage can be measured.

**Steps:**
1. Record the damage dealt by a normal attack against the boss.
2. Activate Rage Mode.
3. Perform an equivalent attack against the shielded boss.
4. Compare the damage values.

**Expected Result:**
- Rage Mode damage is reduced by approximately 90% while the shield is active.
- The shield remains active after receiving regular Rage Mode attacks.

### TC-COM-090 - Prevent Regular Root Attack from Breaking Boss Shield
**Preconditions:**
- The boss shield is active.
- The player can perform regular Root Attacks.

**Steps:**
1. Perform regular Root Attacks against the boss.
2. Inspect the boss shield state.

**Expected Result:**
- Regular Root Attacks do not break the shield.
- The shield remains active.

### TC-COM-091 - Break Boss Shield Through Root Bounce
**Preconditions:**
- The boss shield is active.
- Root Bounce can successfully interact with the boss.

**Steps:**
1. Perform a downward Root Attack against the boss.
2. Verify that Root Bounce successfully registers.
3. Inspect the boss shield state.

**Expected Result:**
- The boss shield breaks.
- The game registers Root Bounce as the action responsible for breaking the shield.

### TC-COM-092 - Break Boss Shield Through Perfect Dodge Counterattack
**Preconditions:**
- The boss shield is active.
- The boss has an eligible attack that can trigger Perfect Dodge.
- The player can perform a counterattack after Perfect Dodge.

**Steps:**
1. Successfully perform a Perfect Dodge against the boss attack.
2. Execute the counterattack within the configured counterattack window.
3. Inspect the boss shield state.

**Expected Result:**
- The counterattack breaks the boss shield.
- The game registers the Perfect Dodge counterattack as the action responsible for breaking the shield.

### TC-COM-093 - Prevent Shield Break Through Other Damage Sources
**Preconditions:**
- The boss shield is active.
- The player can use attacks other than Root Bounce and Perfect Dodge counterattack.

**Steps:**
1. Apply damage to the boss using other available attacks or damage sources.
2. Inspect the boss shield state.

**Expected Result:**
- The shield remains active.
- No unauthorized attack or damage source breaks the shield.

### TC-COM-094 - Trigger Boss Evasive Behavior After Rage Activation
**Preconditions:**
- A boss encounter is active.
- The player has enough Rage to activate Rage Mode.

**Steps:**
1. Activate Rage Mode.
2. Observe the boss behavior.

**Expected Result:**
- The boss detects Rage Mode activation.
- The boss switches to evasive behavior.

### TC-COM-095 - Verify Boss Evasive Behavior Duration
**Preconditions:**
- A boss encounter is active.
- Rage Mode can be activated.
- Boss behavior states and elapsed time can be inspected.

**Steps:**
1. Activate Rage Mode.
2. Measure the duration of the boss evasive behavior.
3. Observe the boss after the evasive period ends.

**Expected Result:**
- Evasive behavior lasts approximately 2–3 seconds.
- The boss resumes its normal combat behavior afterward.

### TC-COM-096 - Verify Boss Evasive Behavior Variants
**Preconditions:**
- A boss with a configured evasive behavior is available.

**Steps:**
1. Activate Rage Mode.
2. Observe the boss evasive behavior.

**Expected Result:**
- The boss performs its configured evasive behavior, such as fleeing, burrowing or moving out of attack range.
- The boss remains part of the encounter and can resume combat.

### TC-COM-097 - Prevent Boss Heavy Attacks During Rage Exit Transition
**Preconditions:**
- A boss encounter is active.
- The player is about to enter the Rage Mode exit transition.

**Steps:**
1. Activate Rage Mode.
2. Allow the Rage Meter to reach 0.
3. Observe the boss behavior throughout the exit transition.

**Expected Result:**
- The boss does not initiate heavy attacks during the approximately 1-second exit transition.

### TC-COM-098 - Resume Boss Heavy Attacks After Rage Exit Transition
**Preconditions:**
- A boss encounter is active.
- The boss has at least one heavy attack.
- Rage Mode is active.

**Steps:**
1. Allow Rage Mode to end.
2. Wait until the exit transition finishes.
3. Continue the boss encounter and observe its attack behavior.

**Expected Result:**
- The restriction on heavy attacks ends after the exit transition.
- The boss can resume its normal heavy attack behavior according to its combat logic.

### TC-COM-099 - Verify Boss Vulnerability After Shield Break
**Preconditions:**
- The boss shield is active.
- The player can break the shield through Root Bounce or Perfect Dodge counterattack.

**Steps:**
1. Break the boss shield.
2. Attempt to damage the boss.
3. Observe the boss vulnerability state.

**Expected Result:**
- The boss enters a vulnerable state.
- The boss can receive damage according to its normal damage rules.

### TC-COM-100 - Verify Boss Vulnerability Duration
**Preconditions:**
- The boss shield can be broken.
- The vulnerability duration is configured to 3 seconds.

**Steps:**
1. Break the boss shield.
2. Measure the duration of the vulnerable state.
3. Observe the boss after the duration expires.

**Expected Result:**
- The boss remains vulnerable for approximately 3 seconds.
- The boss exits the vulnerable state after the configured duration.

### TC-COM-101 - Prevent Boss Shield Regeneration During Current Phase
**Preconditions:**
- The boss is in a shield phase.
- The boss shield can be broken.

**Steps:**
1. Break the boss shield.
2. Wait until the vulnerable state ends.
3. Continue the encounter during the same boss phase.
4. Inspect the shield state.

**Expected Result:**
- The shield remains broken for the remainder of the current phase.
- The shield does not regenerate automatically.

### TC-COM-102 - Execute Counterattack Within Perfect Dodge Window
**Preconditions:**
- The boss shield is active.
- The boss has an eligible attack.
- The counterattack window is configured to 0.5 seconds.

**Steps:**
1. Successfully perform a Perfect Dodge.
2. Execute the counterattack within 0.5 seconds.
3. Inspect the boss shield state.

**Expected Result:**
- The counterattack is accepted.
- The boss shield breaks.

### TC-COM-103 - Reject Counterattack Outside Perfect Dodge Window
**Preconditions:**
- The boss shield is active.
- The boss has an eligible attack.
- The counterattack window is configured to 0.5 seconds.

**Steps:**
1. Successfully perform a Perfect Dodge.
2. Wait longer than 0.5 seconds.
3. Attempt the counterattack.
4. Inspect the boss shield state.

**Expected Result:**
- The counterattack does not qualify as a Perfect Dodge counterattack.
- The boss shield remains active.

### TC-COM-104 - Cancel Root Bounce Recovery with Jump
**Preconditions:**
- The player is airborne.
- A valid `Bounce` target is available.
- The player can execute Root Bounce.

**Steps:**
1. Execute a successful Root Bounce.
2. Press Jump during Root Bounce Recovery.
3. Observe the player's jump behavior.

**Expected Result:**
- Jump cancels Root Bounce Recovery.
- The player performs the permitted jump action.
- Double Jump availability is not restored.

### TC-COM-105 - Cancel Root Bounce Recovery with Dash
**Preconditions:**
- The player is airborne.
- A valid `Bounce` target is available.
- Dash is available and its cooldown has expired.

**Steps:**
1. Execute a successful Root Bounce.
2. Press Dash during Root Bounce Recovery.
3. Observe the player's Dash behavior.

**Expected Result:**
- Dash cancels Root Bounce Recovery.
- Dash executes according to its normal restrictions.
- Dash cooldown starts normally.
- Root Bounce cancellation does not reset Dash cooldown.

### TC-COM-106 - Preserve Combo Sequence After Root Bounce
**Preconditions:**
- The player has started a Root Attack Combo.
- The player is airborne.
- A valid `Bounce` target is available.

**Steps:**
1. Execute the first Root Attack of the combo.
2. Execute Root Bounce before advancing to the next combo attack.
3. Inspect the combo state.
4. Continue the combo when its normal rules allow.

**Expected Result:**
- Root Bounce executes independently of the combo.
- Root Bounce does not consume or advance the combo sequence.
- The combo state follows its normal Recovery and cancellation rules.

### TC-COM-108 - Verify Dash Priority Over Jump
**Preconditions:**
- The player is in an eligible Root Attack Combo Recovery or Root Bounce Recovery.
- Dash and Jump are both available.

**Steps:**
1. Press Jump and Dash simultaneously during the eligible Recovery state.
2. Observe the executed action.

**Expected Result:**
- Dash takes priority over Jump.
- Dash executes if all its restrictions are satisfied.
- Jump does not execute from the same simultaneous input.

### TC-COM-109 - Prevent Dash While Stunned
**Preconditions:**
- The player is Stunned.
- Dash is available.

**Steps:**
1. Attempt to execute Dash while Stunned.
2. Observe player movement.

**Expected Result:**
- Dash does not execute.
- The player remains subject to the Stun effect.

### TC-COM-110 - Prevent Dash During Rage Transitions
**Preconditions:**
- The player can activate Rage Mode.

**Steps:**
1. Activate Rage Mode.
2. Attempt to execute Dash during Rage Transformation.
3. Wait until Rage Exit begins.
4. Attempt to execute Dash during Rage Exit.

**Expected Result:**
- Dash does not execute during either transition.
- Normal Dash availability is preserved according to its cooldown and usage restrictions.

### TC-COM-111 - Verify Independent Protection Sources
**Preconditions:**
- The player can receive damage.
- Damage Invulnerability and Dash Invulnerability can be triggered.

**Steps:**
1. Receive damage and activate Damage Invulnerability.
2. Execute Dash while Damage Invulnerability is active, if Dash is available.
3. Allow one protection source to expire while the other remains active.
4. Attempt to receive damage.
5. Repeat with Rage Mode immunity where applicable.

**Expected Result:**
- Each protection source maintains its own duration.
- Activating one protection source does not reset or extend another.
- The player remains protected while at least one applicable protection source is active.
- The player can receive damage after all applicable protection sources expire.

### TC-COM-112 - Verify Dead State Priority
**Preconditions:**
- The player has health below or equal to the damage of an incoming attack.

**Steps:**
1. Receive damage that reduces health to zero.
2. Attempt to move, Jump, attack and Dash.
3. Attempt to apply additional damage to the player.

**Expected Result:**
- The player enters Dead state.
- Normal gameplay actions cannot execute.
- Additional damage is ignored.
- Dead state takes priority over normal gameplay states.

### TC-COM-113 - End Rage Mode Upon Death
**Preconditions:**
- The player has activated Rage Mode.
- The player can receive lethal damage.

**Steps:**
1. Receive damage that reduces health to zero during Rage Mode.
2. Inspect the Rage state and Rage Meter.
3. Respawn the player.
4. Inspect the Rage state and Rage Meter again.

**Expected Result:**
- Rage Mode ends immediately upon death.
- Rage Meter becomes zero.
- The player respawns without Rage Mode.
- No Rage duration or meter is retained.

### TC-COM-114 - Restore Maximum Health After Respawn
**Preconditions:**
- A checkpoint has been activated.
- The player has less than maximum health.

**Steps:**
1. Receive lethal damage.
2. Wait for the respawn process to complete.
3. Inspect the player's health.

**Expected Result:**
- The player respawns with maximum health.
- Normal player control resumes.

### TC-COM-115 - Preserve Progression After Death
**Preconditions:**
- The player has accumulated XP and currency.
- The player has collected eligible items.
- At least one activity has been completed.
- A checkpoint has been activated.

**Steps:**
1. Record the player's XP, currency, collected items and completed activities.
2. Receive lethal damage.
3. Respawn the player.
4. Inspect all recorded progression data.

**Expected Result:**
- XP and currency remain unchanged.
- Collected permanent items remain available.
- Completed activities remain completed.
- The activated checkpoint remains activated.

### TC-COM-116 - Prevent Damage Below Zero Health
**Preconditions:**
- The player has a known current health value.
- An incoming attack can deal more damage than the remaining health.

**Steps:**
1. Receive damage greater than current health.
2. Inspect current health.

**Expected Result:**
- Current health becomes zero.
- Health never becomes negative.
- The player enters Dead state.

### TC-COM-125 - Prevent Root Bounce Stun on Boss
**Preconditions:**
- A boss is in an active combat phase.
- The boss has the `Bounce` tag.
- The player can execute Root Bounce.

**Steps:**
1. Execute Root Bounce against the boss.
2. Inspect the boss state.

**Expected Result:**
- The boss does not receive the normal Root Bounce Stun effect.
- The boss shield-breaking mechanic is triggered if its shield is active and the interaction is valid.

### TC-COM-126 - Prevent Rage Damage from Breaking Boss Shield
**Preconditions:**
- The boss shield is active.
- The player has activated Rage Mode.

**Steps:**
1. Attack the shielded boss using Rage Mode.
2. Inspect the boss shield state.

**Expected Result:**
- Rage damage is reduced according to the configured shield reduction.
- Rage attacks do not break the boss shield.

### TC-COM-127 - Prevent Vulnerability Duration Extension
**Preconditions:**
- The boss shield has been broken.
- The boss is in its vulnerable state.

**Steps:**
1. Record the vulnerability start time.
2. Continue attacking the boss during vulnerability.
3. Observe the vulnerability end time.

**Expected Result:**
- Additional attacks do not extend the vulnerability duration.
- The boss returns to the appropriate shield state after the configured duration, according to its current phase rules.

### TC-COM-128 - Restore Boss Shield in a New Shield Phase
**Preconditions:**
- The boss has at least two shield phases.
- The shield has been broken during the current phase.

**Steps:**
1. Complete the current boss phase.
2. Trigger the next shield phase.
3. Inspect the boss shield state.

**Expected Result:**
- The shield follows the configuration of the new phase.
- A shield configured as active in the new phase becomes active again.

### TC-COM-129 - Interrupt Root Attack When Receiving Damage
**Preconditions:**
- The player is alive and can attack.
- Damage Invulnerability is inactive.
- An enemy can successfully damage the player.

**Steps:**
1. Execute Root Attack.
2. Receive valid enemy damage during Startup, Active or Recovery.
3. Observe the attack state.

**Expected Result:**
- Root Attack is interrupted immediately.
- The player enters Damage Reaction.
- The remaining attack execution is canceled.
- Pending attack input is discarded.

### TC-COM-130 - Prevent Attack During Damage Reaction
**Preconditions:**
- The player is entering Damage Reaction after receiving damage.

**Steps:**
1. Attempt to execute Root Attack during Damage Reaction.
2. Observe the player's attack state.
3. Wait until Damage Reaction finishes.
4. Attempt Root Attack again.

**Expected Result:**
- Root Attack cannot execute during Damage Reaction.
- Attack becomes available again after Damage Reaction ends, provided no other restriction is active.

### TC-COM-131 - Prevent Damage Reaction Cancellation
**Preconditions:**
- The player is alive.
- Damage Invulnerability is inactive.
- An enemy can successfully damage the player.

**Steps:**
1. Receive valid enemy damage.
2. During Damage Reaction, attempt Jump.
3. Attempt Dash.
4. Attempt Root Attack.
5. Wait until Damage Reaction ends.

**Expected Result:**
- Jump, Dash and Root Attack cannot execute during Damage Reaction.
- Inputs are discarded and are not buffered.
- Normal action availability resumes after Damage Reaction ends, subject to other restrictions.

### TC-COM-132 - Interrupt Dash When Receiving Valid Damage
**Preconditions:**
- The player is executing Dash.
- Dash Invulnerability has expired.
- An enemy can successfully damage the player.

**Steps:**
1. Execute Dash.
2. Receive valid enemy damage after Dash Invulnerability expires.
3. Observe the player's state and Dash cooldown.
4. Attempt to execute Dash again before cooldown expires.

**Expected Result:**
- Dash is interrupted immediately.
- Damage Reaction begins.
- Dash cooldown continues normally.
- Dash cannot execute again before cooldown expires.

### TC-COM-133 - Preserve Dash When Damage Is Prevented
**Preconditions:**
- The player is executing Dash.
- Dash Invulnerability is active.
- An enemy attack can reach the player.

**Steps:**
1. Execute Dash.
2. Receive an enemy attack during Dash Invulnerability.
3. Observe the player's state and Dash execution.

**Expected Result:**
- The attack does not deal damage.
- Damage Reaction is not triggered.
- Dash continues normally.

### TC-COM-134 - Interrupt Root Bounce When Receiving Valid Damage
**Preconditions:**
- The player can execute Root Bounce.
- Damage Invulnerability is inactive.
- An enemy can successfully damage the player.

**Steps:**
1. Execute Root Bounce against a valid target.
2. Receive valid enemy damage during Root Bounce execution.
3. Observe the attack state and vertical movement.

**Expected Result:**
- Root Bounce is interrupted immediately.
- Damage Reaction begins.
- If the bounce impulse has not been applied, it is canceled.
- If the bounce impulse has already been applied, it is not reversed.

### TC-COM-135 - Preserve Root Bounce When Damage Is Prevented
**Preconditions:**
- The player can execute Root Bounce.
- An applicable protection source is active.
- An enemy attack can reach the player.

**Steps:**
1. Execute Root Bounce against a valid target.
2. Receive an enemy attack while protected.
3. Observe Root Bounce execution.

**Expected Result:**
- The enemy attack does not deal damage.
- Damage Reaction is not triggered.
- Root Bounce continues normally.               

### TC-COM-136 - Interrupt Third Combo Attack When Receiving Damage
**Preconditions:**
- The player can execute the third Root Attack Combo hit.
- Damage Invulnerability is inactive.
- An enemy can successfully damage the player.

**Steps:**
1. Execute the first and second combo attacks.
2. Execute the third combo attack.
3. Receive valid enemy damage during Startup, Active or Recovery.
4. Observe the attack state.

**Expected Result:**
- The third combo attack is interrupted immediately.
- Damage Reaction begins.
- The remaining attack execution is canceled.
- No special resistance to Damage Reaction is applied.
### TC-COM-137 - Verify Damage Reaction Duration
**Preconditions:**
- The player is alive.
- Damage Invulnerability is inactive.
- An enemy can successfully damage the player.

**Steps:**
1. Receive valid enemy damage.
2. Measure the duration of Damage Reaction.
3. Attempt Attack, Jump and Dash during the reaction.
4. Wait until the reaction ends.

**Expected Result:**
- Damage Reaction lasts approximately 0.25 seconds.
- Attack, Jump and Dash cannot execute during the reaction.
- Normal action availability resumes after the reaction, subject to other restrictions.