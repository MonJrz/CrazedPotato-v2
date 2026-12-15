## REQ-JMP-001 - Jump Action

## Description

The player shall be able to perform an initial jump when the jump input is pressed while grounded.

The jump action shall apply an upward impulse to the player's Rigidbody.

The player shall follow the configured gravity behavior during ascent and descent.

A jump input received while the player is airborne shall not be stored for automatic execution upon landing.

## Acceptance Criteria

**AC-JMP-001 - Initial Jump**

The player shall perform an upward jump when the Space key is pressed while grounded.

**AC-JMP-002 - Airborne Jump Restriction**

A jump input received while the player is airborne shall not trigger an additional jump unless an additional jump is explicitly available through the Double Jump functionality.

**AC-JMP-003 - No Automatic Jump After Landing**

The player shall not automatically jump upon landing as a result of an input received while airborne.

**AC-JMP-004 - Jump Input Registration**

Holding the jump input shall not automatically generate repeated jump actions.

A new jump action shall require a new press after the input has been released.

**AC-JMP-005 - Gravity During Descent**

The player shall descend naturally under the configured gravity behavior.

The configured fall multiplier shall increase downward acceleration while the player is airborne and descending.

**AC-JMP-006 - Ground Collision**

The player shall correctly collide with valid ground surfaces and return to a grounded state after landing.

## Related Test Cases

TC-JMP-001 - Perform Initial Jump.

TC-DJMP-005 - Prevent Automatic Jump While Holding Input.

TC-DJMP-006 - Jump Again After Input Release.


## REQ-DJMP-001 - Double Jump

## Description

The player shall be able to perform a second jump while airborne, provided that an additional jump is available.

The maximum number of jumps shall be configurable.

The available jumps shall be restored when the player lands on a valid ground surface.

Each additional jump shall apply an upward impulse independently of the player's current vertical movement direction.


## Acceptance Criteria

**AC-DJMP-001 - Second Jump While Ascending**

The player shall be able to perform a second jump while ascending, provided that the jump input is released and pressed again.

**AC-DJMP-002 - Second Jump While Descending**

The player shall be able to perform a second jump while descending, provided that the jump input is released and pressed again.

**AC-DJMP-003 - Maximum Jump Count**

The player shall not perform more jumps than the configured maximum number of jumps before landing.

The default configuration shall allow two jumps.

**AC-DJMP-004 - Jump Restoration**

The available jumps shall be restored when the player lands on a valid ground surface.

**AC-DJMP-005 - Jump Input Release Requirement**

The player shall release the jump input before another jump can be registered.

Holding the jump input shall not automatically trigger the next available jump.

**AC-DJMP-006 - Independent Upward Impulse**

An additional jump shall apply an upward impulse regardless of whether the player is currently ascending or descending.

## Related Test Cases

TC-DJMP-001 - Perform Second Jump While Ascending.

TC-DJMP-002 - Perform Second Jump While Descending.

TC-DJMP-003 - Prevent Third Jump.

TC-DJMP-004 - Restore Jumps After Landing.

TC-DJMP-005 - Prevent Automatic Jump While Holding Input.

TC-DJMP-006 - Jump Again After Input Release.