# Player Movement - Test Cases

### TC-MOV-001 - Horizontal Player Movement

**Objective**

Verify that the player moves horizontally in both directions according to the configured input controls.

**Preconditions**

- The game is running.
- The `02-Level1` scene is loaded.
- The player is positioned on the ground.

**Steps to Reproduce**

1. Press and hold the D key or Right Arrow key.
2. Observe the player's horizontal movement.
3. Release the movement key.
4. Press and hold the A key or Left Arrow key.
5. Observe the player's horizontal movement.
6. Release the movement key.

**Expected Results**

1. The player moves horizontally to the right while the D or Right Arrow key is pressed.
2. The player moves horizontally to the left while the A or Left Arrow key is pressed.
3. The player stops moving horizontally when the movement key is released.
4. Movement responds correctly to both directional inputs.

**Execution Method:** Manual

---

### TC-MOV-002 - Maintain Facing Orientation After Stopping

**Objective**

Verify that the player maintains the last facing direction after movement input is released.

**Preconditions**

- The game is running.
- The `02-Level1` scene is loaded.
- The player is positioned on the ground.

**Steps to Reproduce**

1. Press and hold the D key or Right Arrow key.
2. Observe the player's facing direction.
3. Release the movement key.
4. Observe the player's orientation after stopping.
5. Press and hold the A key or Left Arrow key.
6. Observe the player's facing direction.
7. Release the movement key.
8. Observe the player's orientation after stopping.

**Expected Results**

1. The player faces right while moving to the right.
2. The player maintains the right-facing orientation after stopping.
3. The player faces left while moving to the left.
4. The player maintains the left-facing orientation after stopping.

**Execution Method:** Manual

---

### TC-MOV-003 - Restrict Player Movement Along the Z-Axis

**Objective**

Verify that player movement is restricted to the X-axis.

**Preconditions**

- The game is running.
- The `02-Level1` scene is loaded.
- The player is positioned on the ground.

**Steps to Reproduce**

1. Record the player's initial Z position.
2. Press and hold the D key or Right Arrow key.
3. Observe the player's position.
4. Release the movement key.
5. Press and hold the A key or Left Arrow key.
6. Observe the player's position.
7. Release the movement key.

**Expected Results**

1. The player moves along the X-axis according to the directional input.
2. The player's Z position remains unchanged.
3. No unintended movement occurs along the Z-axis.

**Execution Method:** Manual

---

### TC-MOV-004 - Verify Gravity and Ground Collision

**Objective**

Verify that gravity affects the player and that ground collision prevents the player from falling through the ground.

**Preconditions**

- The game is running.
- The `02-Level1` scene is loaded.
- The Ground object is configured with the Ground layer.

**Steps to Reproduce**

1. Launch the scene and observe the player under the effect of gravity.
2. Allow the player to fall toward the ground.
3. Observe the player's interaction with the ground.
4. Verify that the player remains on the ground after landing.

**Expected Results**

1. Gravity causes the player to fall when not supported by the ground.
2. The player collides with the ground.
3. The player does not fall through the ground.
4. The player remains grounded after landing.

**Execution Method:** Manual

---

## 3. References

- REQ-MOV-001 - Player Movement.
- TP-MOV-001 - Player Movement Test Plan.
- TR-MOV-001 - Player Movement Test Report.