# Boss Combat Interaction - Functional Requirements

**Document:** `BossCombatInteraction.md`  
**Requirement ID:** `REQ-COM-007`

## REQ-COM-007 - Boss Combat Interaction

### REQ-COM-007.1 - Manage Boss Shield Phases

The boss shall support shielded combat phases.

**Acceptance Criteria:**
- Each boss shall have at least one shielded combat phase.
- Boss shield state shall be configurable.
- While the shield is active, Rage Mode damage against the boss is reduced by approximately 90%.
- The shield remains active until a valid shield-breaking action is performed.
- Shield behavior shall be configurable per boss.

### REQ-COM-007.2 - Break Boss Shield Through Specific Combat Actions

The boss shield shall only be breakable through designated combat actions.

**Acceptance Criteria:**
- The shield can be broken through a successful Root Bounce against the boss.
- The shield can also be broken through a counterattack performed after a successful Perfect Dodge.
- The counterattack must be executed within an initial configurable window of 0.5 seconds after Perfect Dodge.
- A regular Root Attack cannot break the shield.
- Other damage sources cannot break the shield.
- Once the shield is broken, the boss enters a vulnerable state.
- Initial boss vulnerability duration is 3 seconds.
- Vulnerability duration is configurable.
- Additional attacks during vulnerability do not extend its duration.
- The shield remains broken for the remainder of the current shield phase.
- The shield does not regenerate automatically during the same phase.
- The shield can become active again only when the boss enters a new shield phase that defines it as active.
- The vulnerability timer starts immediately when the boss shield is broken, regardless of any shield-break reaction animation.
- Boss reaction animations do not delay or extend the vulnerability duration.

### REQ-COM-007.3 - Trigger Boss Evasive Behavior During Rage Activation

The boss shall react to the player's Rage Mode activation.

**Acceptance Criteria:**
- Rage Mode activation triggers an evasive boss behavior.
- Initial evasive behavior duration is configurable, starting at 2–3 seconds.
- Evasive behavior may include fleeing, burrowing or flying out of the player's reach.
- The boss resumes its normal combat behavior after the evasive period.
- Evasive behavior does not automatically break or remove the boss shield.
- The boss remains subject to its normal combat phase and shield rules during this behavior.

### REQ-COM-007.4 - Restrict Boss Heavy Attacks During Rage Exit

The boss shall not initiate heavy attacks during the player's Rage Exit transition.

**Acceptance Criteria:**
- The boss cannot initiate heavy attacks during the 1-second Rage Exit transition.
- Existing boss attacks may follow their normal completion rules.
- The boss can resume initiating heavy attacks after Rage Exit completes.
- This restriction does not disable other valid boss behaviors.

### REQ-COM-007.5 - Preserve Boss Combat Rules During Rage Mode

Rage Mode shall not bypass essential boss combat mechanics.

**Acceptance Criteria:**
- Rage Mode cannot automatically defeat a boss.
- Boss health remains active and follows normal damage rules.
- Boss shield phases remain functional during Rage Mode.
- Rage damage is reduced while the boss shield is active.
- The boss can be damaged normally during its vulnerable state after the shield breaks, subject to its other combat rules.
- Boss-specific mechanics and phase transitions remain functional during Rage Mode.
- Bosses are not affected by the normal Root Bounce Stun effect.