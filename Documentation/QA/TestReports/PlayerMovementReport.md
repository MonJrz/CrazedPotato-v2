# Player Movement - Test Report

## 1. General Information

| Field | Value |
|---|---|
| Project | Crazed Potato |
| Test Run ID | TR-MOV-001 |
| Test Plan | TP-1: Player Movement - Test Plan |
| Product Version | 1.0.0 |
| Scene | 02-Level1 |
| Feature | Horizontal Player Movement |
| Script | PlayerController |
| Engine | Unity 6 |
| Test Environment | Unity 6 - Windows |
| Execution Date | November 26, 2026 |
| Test Type | Functional Testing |
| Executed By | MonJrz |
| Overall Status | Passed |

## 2. Test Objective

Verify horizontal player movement, visual orientation, Z-axis restriction, gravity and ground collision behavior.

## 3. Test Environment

- Unity 3D Project.
- Input System: Unity Input System.
- Physics Component: Rigidbody.
- Temporary visual representation: 2D Sprite.
- Movement Axes: X (horizontal), Y (vertical), Z (depth).

## 4. Test Execution Summary

| Metric | Result |
|---|---:|
| Total Test Cases | 7 |
| Passed | 7 |
| Failed | 0 |
| Blocked | 0 |
| Not Executed | 0 |
| Pass Rate | 100% |

## 5. Test Results

| Test Case ID | Test Case / Description | Expected Result | Actual Result | Status |
|---|---|---|---|---|
| TC-MOV-001 | Horizontal Player Movement - Press D or Right Arrow | Player moves right. | Player moves correctly to the right. | PASSED |
| TC-MOV-002 | Press A or Left Arrow | Player moves left. | Player moves correctly to the left. | PASSED |
| TC-MOV-003 | Restrict Player Movement Along the Z-Axis | Player remains restricted to the X-axis. | Player movement remained restricted to the X-axis. | PASSED |
| TC-MOV-004 | Release Movement Key | Player stops immediately. | Player stops correctly. | PASSED |
| TC-MOV-005 | Maintain Right-Facing Orientation After Stopping | Orientation remains right-facing. | Right-facing orientation is maintained. | PASSED |
| TC-MOV-006 | Maintain Left-Facing Orientation After Stopping | Orientation remains left-facing. | Left-facing orientation is maintained. | PASSED |
| TC-MOV-007 | Verify Gravity and Ground Collision | Player interacts correctly with gravity and ground collision. | Gravity and ground collision behaved correctly. | PASSED |

## 6. Execution Observations

The player demonstrated the expected horizontal movement, stopped correctly after movement input was released, maintained the correct facing orientation, remained restricted to the X-axis, and interacted correctly with gravity and ground collision.

No defects were identified during this test execution.

A temporary Sprite is being used to verify visual orientation changes. The Orientation GameObject allows visual elements to rotate independently from the player's main physics object.

## 7. Conclusion

The Player Movement functionality passed all executed test cases.

Based on the results obtained, the tested functionality meets the defined acceptance criteria for this test cycle.

**Final Status: PASSED**

## 8. Evidence

Pending evidence:

- Screenshot of the Player hierarchy.
- Screenshot of Rigidbody.

## 9. References

- Test Plan: TP-1 - Player Movement
- Test Run: TR-MOV-001
- Test Management Tool: Kiwi TCMS
