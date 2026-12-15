## REQ-MOV-001 - Player Movement


## Description

The player shall be able to move horizontally along the X-axis according to the configured directional input controls.

The player's visual orientation shall update according to the movement direction and remain unchanged when movement input is released.

The player shall remain restricted to the X-axis during horizontal movement.

Gravity and ground collision shall affect the player according to the configured physics behavior.

## Acceptance Criteria

**AC-MOV-001 - Horizontal Movement**

The player shall move to the right when the D key or Right Arrow key is pressed.

The player shall move to the left when the A key or Left Arrow key is pressed.

**AC-MOV-002 - Facing Orientation**

The player's visual orientation shall face the direction of movement.

When movement input is released, the player shall maintain the last facing direction.

**AC-MOV-003 - Z-Axis Restriction**

The player's movement shall be restricted to the X-axis.

Horizontal movement input shall not cause unintended displacement along the Z-axis.

**AC-MOV-004 - Gravity and Ground Collision**

Gravity shall affect the player when the player is not supported by the ground.

The player shall collide with valid ground surfaces and shall not fall through them.

## Related Test Cases

TC-MOV-001 - Horizontal Player Movement.

TC-MOV-002 - Maintain Facing Orientation After Stopping.

TC-MOV-003 - Restrict Player Movement Along the Z-Axis.

TC-MOV-007 - Verify Gravity and Ground Collision.