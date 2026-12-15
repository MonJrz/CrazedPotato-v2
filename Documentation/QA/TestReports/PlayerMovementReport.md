# Player Movement - Test Report

## 1. General Information

| Field | Value |
|---|---|
| Project | Crazed Potato |
| Test Run ID | TR-MOV-001 |
| Test Plan | TP-MOV-001: Player Movement - Test Plan |
| Product Version | 1.0.0 |
| Scene | 02-Level1 |
| Feature | Player Movement |
| Script | PlayerController |
| Engine | Unity 6 |
| Test Environment | Unity 6 - Windows |
| Execution Date | November 26, 2026 |
| Test Type | Functional Testing |
| Executed By | MonJrz |
| Overall Status | Passed |

## 2. Test Objective

Verify horizontal player movement, visual orientation after stopping, Z-axis movement restriction, gravity, and ground collision behavior.

## 3. Test Environment

- Unity 3D Project.
- Input System: Unity Input System.
- Physics Component: Rigidbody.
- Temporary visual representation: 2D Sprite.
- Movement Axes: X (horizontal), Y (vertical), Z (depth).
- Ground Layer configuration.
- Scene: 02-Level1.

## 4. Test Execution Summary

| Metric | Result |
|---|---:|
| Total Test Cases | 4 |
| Passed | 4 |
| Failed | 0 |
| Blocked | 0 |
| Not Executed | 0 |
| Pass Rate | 100% |

## 5. Test Results

| Test Case ID | Test Case / Description | Expected Result | Actual Result | Status |
|---|---|---|---|---|
| TC-MOV-001 | Horizontal Player Movement | Player moves horizontally in both directions according to the input. | Player moved correctly to the right and left. | PASSED |
| TC-MOV-002 | Maintain Facing Orientation After Stopping | Player maintains the last facing direction after movement input is released. | Player maintained the correct facing orientation after stopping in both directions. | PASSED |
| TC-MOV-003 | Restrict Player Movement Along the Z-Axis | Player remains restricted to the X-axis and does not move along the Z-axis. | Player movement remained restricted to the X-axis. | PASSED |
| TC-MOV-007 | Verify Gravity and Ground Collision | Gravity affects the player, and ground collision prevents the player from falling through the ground. | Gravity and ground collision behaved correctly. | PASSED |

## 6. Execution Observations

The player demonstrated the expected horizontal movement in both directions.

The player's visual orientation was maintained correctly after movement input was released.

Movement remained restricted to the X-axis, and no unintended movement along the Z-axis was observed.

Gravity and ground collision behaved as expected.

No defects were identified during this test execution.

A temporary Sprite is being used to verify visual orientation changes. The Orientation GameObject allows visual elements to rotate independently from the player's main physics object.

## 7. Conclusion

The Player Movement functionality passed all four executed test cases.

Based on the results obtained, the tested functionality meets the defined acceptance criteria for this test cycle.

**Final Status: PASSED**

## 8. Evidence

Pending evidence:

- Screenshot of the Player hierarchy.
- Screenshot of Rigidbody configuration.
- Evidence of horizontal movement and orientation behavior.
- Evidence of gravity and ground collision behavior.

## 9. References

- Test Plan: TP-MOV-001 - Player Movement.
- Test Run: TR-MOV-001.
- Requirement: REQ-MOV-001 - Player Movement.
- Test Management Tool: Kiwi TCMS.