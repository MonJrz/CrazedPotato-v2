# Combat Design

## 1. General Information

| Field | Description |
|---|---|
| Project | Crazed Potato |
| System | Combat |
| Document ID | GDD-COM-001 |
| Version | 1.0 |
| Status | Initial Design |

## 2. Design Objective

The combat system must make the player feel powerful and destructive while maintaining a strong emphasis on precision, timing, and positioning.

The player should be encouraged to remain aggressive, but every mistake must carry a meaningful consequence.

### 2.1 Combat Design Principles

- Aggressive and fast-paced combat.
- Precise attacks with defined execution windows.
- Meaningful risk and reward.
- Strong visual and mechanical feedback.
- Integration between combat and platforming.
- Player skill must remain more important than button mashing.

## 3. Root Attack

### 3.1 General Behavior

Root Attack is the player's primary offensive action.

The player can attack forward while grounded or airborne. Directional aiming is not supported.

### 3.2 Attack Properties

| Parameter | Initial Value |
|---|---:|
| Startup | 3–4 frames |
| Active Frames | 3–4 frames |
| Recovery | 8–10 frames |
| Range | Approximately 1.5 times player width |
| Hit Stop | 2–3 frames |
| Attack Buffer | 5–6 frames |

All parameters must be configurable.

### 3.3 Attack States

Each attack follows three states:

1. **Startup:** The attack begins but cannot deal damage.
2. **Active:** The attack can hit valid targets.
3. **Recovery:** The attack has finished, and the player must complete its recovery unless a permitted cancel occurs.

A single attack cannot damage the same enemy more than once.

### 3.4 Root Attack Combo

Root Attack consists of three consecutive attacks.

| Attack | Characteristics |
|---|---|
| First Hit | Fast attack with short recovery. |
| Second Hit | Fast attack with short recovery. |
| Third Hit | Higher damage, stronger knockback and longer recovery. |

The third hit is the combo's finishing attack.

**Combo Rules:**

- The player can chain attacks using the Input Buffer.
- The combo resets if the next attack is not initiated within a configurable input window.
- The first and second hits can cancel their recovery through Jump or Dash.
- The third hit cannot be canceled during recovery.
- The player cannot start another combo until the third hit's recovery is completed.
- After recovery, the combo resets to the first hit.

### 3.5 Enemy Interaction

- Basic enemies can be interrupted by the third hit.
- Heavy enemies resist significant knockback.
- Bosses do not receive significant knockback by default.

### 3.6 Movement During Attacks

- Grounded attacks slightly advance the player.
- The player stops most horizontal movement while attacking on the ground.
- Airborne attacks preserve horizontal momentum.

## 4. Root Bounce

### 4.1 General Behavior

Root Bounce is an aerial offensive action that connects combat with platforming.

While airborne, the player can perform a downward Root Attack.

### 4.2 Successful Enemy Impact

When the downward attack hits an enemy:

- The enemy receives reduced damage.
- The enemy is stunned for approximately 0.8–1 second.
- The player receives an upward impulse.
- The player does not recover or restore the double jump.

Root Bounce provides vertical mobility independently of the player's remaining jumps.

### 4.3 Environmental Interaction

- Hitting the ground without an enemy does not produce an upward impulse.
- Certain designated objects can support Root Bounce.
- Certain hazards, such as spikes, may support this interaction when explicitly designed to do so.
- Enemies that cannot be bounced on require alternative combat strategies.

## 5. Dash and Perfect Dodge

### 5.1 Dash

The player can perform a short Dash both on the ground and in the air.

| Parameter | Initial Value |
|---|---:|
| Duration | Approximately 10 frames |
| Invulnerability | First 6–7 frames |
| Cooldown | Approximately 0.35 seconds |
| Air Usage | Once per jump |

Dash is a defensive and mobility action.

### 5.2 Perfect Dodge

A Perfect Dodge occurs when the player avoids an incoming attack immediately before impact.

Effects:

- Slightly slows down time for approximately 0.15 seconds.
- Grants 10 additional Rage.
- Creates an opportunity for a counterattack.

The precise detection window must be established during implementation and playtesting.

## 6. Damage and Health System

### 6.1 Player Health

The player uses a numerical health bar.

| Parameter | Initial Value |
|---|---:|
| Maximum Health | 100 HP |
| Basic Enemy Damage | 10 HP |
| Heavy Enemy Damage | 15 HP |
| Boss Damage | 30 HP |
| Damage Invulnerability | Approximately 1 second |

Maximum health can be increased through progression.

### 6.2 Damage Feedback

When the player receives damage:

- Health decreases according to the incoming attack.
- The player receives minor knockback.
- The player gains temporary damage invulnerability.
- Visual blinking communicates the invulnerability period.

Knockback should not unfairly force the player off platforms.

### 6.3 Enemy Attack Telegraphs

Enemy attacks must provide clear visual warnings.

| Enemy Type | Initial Telegraph |
|---|---:|
| Basic Enemy | 18–24 frames |
| Heavy Enemy | 30–45 frames |
| Boss | 45–60 frames |

Attack telegraphs must communicate the incoming threat clearly enough for the player to react.

## 7. Rage System

### 7.1 Rage Meter

Rage Meter ranges from 0 to 100.

Initial Rage generation values:

| Action | Rage |
|---|---:|
| Successful Root Attack execution | +3 |
| Complete three-hit combo | +5 bonus |
| Successful Root Bounce | +8 |
| Perfect Dodge | +10 |
| Receiving damage | 0 |

Rage generation is based on successful actions, not the number of enemies hit by a single attack.

Rage does not decrease automatically outside Rage Mode.

Rage is not generated while Rage Mode is active.

### 7.2 Rage Mode Activation

- Activation is manual.
- Rage Meter must reach 100.
- Activation requires sufficient physical space for the transformation.
- If there is insufficient space, activation fails and Rage Meter is preserved.

### 7.3 Rage Mode Properties

| Parameter | Initial Value |
|---|---|
| Duration | Approximately 6 seconds |
| Player Scale | 1.8x |
| Damage | Increased |
| Attack Range | Increased |
| Defense | Complete immunity to enemy damage and projectiles |
| Jump Height | Approximately 70% of normal height |
| Rage Consumption | Linear depletion to zero |

The player becomes significantly larger and gains increased offensive power.

### 7.4 Environmental Restrictions

During Rage Mode:

| Threat or Condition | Behavior |
|---|---|
| Enemies | Immune to their damage |
| Projectiles | Immune to their damage |
| Environmental hazards | Immune to their damage |
| Falling into the void | Fatal |
| Narrow passages | Block physical movement |
| Insufficient transformation space | Prevents activation |
| Crushers | Do not damage the player, but remain physical obstacles |

The player retains the double jump during Rage Mode, although jump height is reduced.

Environmental immunity does not eliminate physical collision or the risk of falling.

### 7.5 Rage Mode Exit

When Rage Meter reaches zero:

- Rage Mode ends.
- The player transitions back to normal size.
- The transition lasts approximately one second.
- The player remains immune during the transition.

## 8. Boss Interaction with Rage Mode

Boss encounters must remain skill-based even when Rage Mode is available.

### 8.1 Shielded Phases

Certain boss phases use a protective shield.

During these phases:

- Rage damage is reduced by approximately 90%.
- The shield can only be broken through Root Bounce or a counterattack following Perfect Dodge.

### 8.2 Boss Reaction

When the player activates Rage Mode:

- The boss temporarily switches to an evasive behavior.
- Possible behaviors include fleeing, burrowing or flying out of reach.
- The evasive period lasts approximately 2–3 seconds.
- The boss then returns to its normal combat behavior.

Bosses do not initiate heavy attacks during the player's Rage Mode exit transition.

## 9. Platforming Integration

The combat system must preserve the precision of the platforming controls.

Initial movement-related parameters:

| Mechanic | Initial Value |
|---|---:|
| Coyote Time | 6 frames |
| Jump Buffer | 6 frames |
| Variable Jump | Holding Jump increases jump height |

Root Bounce and Dash must integrate with the existing movement and jump systems without introducing inconsistent input behavior.

## 10. Playtesting

### 10.1 Prototype Environment

The initial combat prototype should use a graybox arena containing:

- The player.
- One basic enemy.
- Basic collision geometry.
- No final character art or visual effects.

### 10.2 Success Criteria

The prototype must be evaluated using these questions:

1. Can a new player understand how to attack within 30 seconds without instructions?
2. Does hitting an enemy feel satisfying without final art or sound?
3. Do players naturally attempt to use Dash and Root Bounce?
4. After dying, can players identify the mistake that caused their death?

### 10.3 Initial Playtest

At least three people unfamiliar with the project should test the prototype for approximately two minutes.

They should answer:

- Did you understand how to attack without explanation?
- Did attacking feel satisfying?
- Would you want to continue playing?

### 10.4 Iteration Priorities

If attacks do not feel satisfying, adjust these parameters before adding more systems:

1. Hit Stop.
2. Knockback.
3. Startup duration.

The combat prototype must be validated through playtesting before expanding its scope.