# Jump System - Test Cases

### TC-JMP-001 - Perform Initial Jump

**Objective**

Verify that the player can perform an initial jump when grounded.

**Preconditions**

- The game is running.
- The `02-Level1` scene is loaded.
- The player is standing on the ground.

**Steps to Reproduce**

1. Press the Space key once.
2. Observe the player's vertical movement.

**Expected Results**

1. The player performs an upward jump.
2. The player's vertical velocity becomes positive.
3. The player leaves the ground.

**Execution Method:** Automated

**Automation Reference**

- Test Script: `PlayerControllerTests.cs`
- Test Method: `Player_PerformsInitialJump_WhenSpaceIsPressed`
- Framework: Unity Test Framework (PlayMode).

---

### TC-DJMP-001 - Perform Second Jump While Ascending

**Objective**

Verify that the player can perform a second jump while still ascending from the initial jump.

**Preconditions**

- The game is running.
- The `02-Level1` scene is loaded.
- The player is standing on the ground.
- The player has two available jumps.

**Steps to Reproduce**

1. Press Space to perform the initial jump.
2. While the player is still ascending, release Space.
3. Press Space again.
4. Observe the player's vertical movement.

**Expected Results**

1. The player performs the initial jump.
2. The second jump is successfully executed while the player is ascending.
3. The second jump applies an upward impulse.
4. The player's vertical velocity increases upward.

**Execution Method:** Manual

---

### TC-DJMP-002 - Perform Second Jump While Descending

**Objective**

Verify that the player can perform a second jump while descending from the initial jump.

**Preconditions**

- The game is running.
- The `02-Level1` scene is loaded.
- The player is standing on the ground.
- The player has two available jumps.

**Steps to Reproduce**

1. Press Space to perform the initial jump.
2. Release Space.
3. Wait until the player reaches the apex and starts descending.
4. Press Space again before the player lands.
5. Observe the player's vertical movement.

**Expected Results**

1. The player performs the initial jump.
2. The player starts descending.
3. The second jump is successfully executed.
4. The player's vertical movement changes from descending to ascending.

**Execution Method:** Manual

---

### TC-DJMP-003 - Prevent Third Jump

**Objective**

Verify that the player cannot perform more than two jumps before landing.

**Preconditions**

- The game is running.
- The `02-Level1` scene is loaded.
- The player is standing on the ground.
- The player has two available jumps.

**Steps to Reproduce**

1. Press Space to perform the initial jump.
2. Release Space and press it again to perform the second jump.
3. Wait until the player starts descending.
4. Release Space and press it a third time before landing.
5. Observe the player's vertical movement.

**Expected Results**

1. The player performs the initial jump.
2. The player successfully performs the second jump.
3. The third jump input is ignored.
4. The player continues descending without receiving another upward impulse.
5. No additional jump is available until the player lands.

**Execution Method:** Automated

**Automation Reference**

- Test Script: `PlayerControllerTests.cs`
- Test Method: `Player_PreventsThirdJump_BeforeLanding`
- Framework: Unity Test Framework (PlayMode).

---

### TC-DJMP-004 - Restore Jumps After Landing

**Objective**

Verify that the player's available jumps are restored after landing on valid ground.

**Preconditions**

- The game is running.
- The `02-Level1` scene is loaded.
- The player is standing on the ground.
- The player has two available jumps.

**Steps to Reproduce**

1. Press Space to perform the initial jump.
2. Release Space and press it again to perform the second jump.
3. Release Space.
4. Allow the player to land on the ground.
5. Press Space again after landing.

**Expected Results**

1. The player successfully performs two jumps.
2. The player lands on the ground.
3. The available jumps are restored after landing.
4. The player can perform another initial jump.

**Execution Method:** Manual

---

### TC-DJMP-005 - Prevent Automatic Jump While Holding Input

**Objective**

Verify that holding the jump input does not automatically trigger additional jumps.

**Preconditions**

- The game is running.
- The `02-Level1` scene is loaded.
- The player is standing on the ground.

**Steps to Reproduce**

1. Press and hold Space to perform the initial jump.
2. Keep holding Space while the player is airborne.
3. Allow the player to land without releasing Space.
4. Observe the player's behavior after landing.

**Expected Results**

1. The player performs the initial jump.
2. Holding Space does not automatically trigger additional jumps.
3. The player remains grounded after landing.
4. The player does not jump again until Space is released and pressed again.

**Execution Method:** Manual

---

### TC-DJMP-006 - Jump Again After Input Release

**Objective**

Verify that the player can jump again after releasing and pressing the jump input.

**Preconditions**

- The game is running.
- The `02-Level1` scene is loaded.
- The player is standing on the ground.

**Steps to Reproduce**

1. Press and hold Space to perform the initial jump.
2. Keep holding Space until the player lands.
3. Release Space.
4. Press Space again.
5. Observe the player's vertical movement.

**Expected Results**

1. The player performs the initial jump.
2. Holding Space does not trigger another jump automatically.
3. Releasing Space allows a new jump input to be registered.
4. Pressing Space again while grounded triggers a new jump.

**Execution Method:** Manual

---

## 3. References

- REQ-JMP-001 - Jump Action.
- REQ-DJMP-001 - Double Jump.
- TP-JMP-001 - Jump System Test Plan.
- TR-JMP-001 - Jump System Test Report.
- Unity Test Framework documentation.