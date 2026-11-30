# Player Movement – Test Report

## 1. General Information

| Field | Description |
|---|---|
| Project | Crazed Potato |
| Scene | 02-Level1 |
| Feature | Horizontal Player Movement |
| Script | PlayerController |
| Engine | Unity 6 |
| Test Type | Functional Testing |
| Overall Status | Passed |

## 2. Test Objective

Verify that the player can move horizontally, change its visual orientation according to the movement direction, and stop correctly when movement input is released.

## 3. Test Environment

- Unity 3D Project.
- Input System: Unity Input System.
- Physics Component: Rigidbody.
- Temporary Visual Representation: 2D Sprite.
- Movement Axes: X (horizontal), Y (vertical), Z (depth).

## 4. Test Execution Results

| Test Case ID | Test Description | Expected Result | Actual Result | Status |
|---|---|---|---|---|
| TC-MOV-001 | Press D or Right Arrow | Player moves right. | Player moves correctly to the right. | Passed |
| TC-MOV-002 | Press A or Left Arrow | Player moves left. | Player moves correctly to the left. | Passed |
| TC-MOV-003 | Release movement key | Player stops immediately. | Player stops correctly. | Passed |
| TC-MOV-004 | Stop after moving right | Player maintains right-facing orientation. | Orientation is maintained. | Passed |
| TC-MOV-005 | Stop after moving left | Player maintains left-facing orientation. | Orientation is maintained. | Passed |

## 5. Test Summary

- Total test cases executed: 5
- Passed: 5
- Failed: 0
- Bugs found: 0

## 6. Observations

- A temporary Sprite is being used to verify visual orientation changes.
- The Orientation GameObject allows visual elements to rotate independently from the player's main physics object.
- Gravity behavior and Z-axis movement restriction have not yet been tested.

## 7. Test Evidence

Pending evidence:

- Screenshot of the Player hierarchy.
- Screenshot of Rigidbody