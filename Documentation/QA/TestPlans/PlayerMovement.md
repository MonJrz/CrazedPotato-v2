# Player Movement - Test Plan

## 1. General Information

| Field | Value |
|---|---|
| Project | Crazed Potato |
| Test Plan ID | TP-MOV-001 |
| Feature | Player Movement |
| Product Version | 1.0.0 |
| Engine | Unity 6 |
| Test Environment | Unity 6 - Windows |
| Test Type | Functional Testing |
| Test Approach | Manual Testing |
| Status | Executed |

## 2. Test Objectives

Verify that the player can move horizontally in both directions according to the configured input controls.

Verify that the player's visual orientation is maintained after movement input is released.

Verify that player movement is restricted to the X-axis.

Verify that gravity and ground collision behave correctly during gameplay.

## 3. Scope

### In Scope

- Horizontal movement to the right.
- Horizontal movement to the left.
- Maintaining facing orientation after stopping.
- Restricting player movement along the Z-axis.
- Gravity behavior.
- Ground collision and landing behavior.

### Out of Scope

- Jump functionality.
- Double jump functionality.
- Player animations.
- Audio feedback.
- Combat and attack mechanics.
- Environmental interactions affecting movement.

## 4. Test Strategy

### Manual Testing

Manual functional tests verify player movement and physics behavior through direct gameplay and keyboard input.

The tester observes the player's horizontal movement, visual orientation, position along the Z-axis, gravity, and ground collision behavior.

### Automated Testing

Automated testing is not currently implemented for this feature.

## 5. Test Cases

| Test Case ID | Description |
|---|---|
| TC-MOV-001 | Horizontal Player Movement |
| TC-MOV-002 | Maintain Facing Orientation After Stopping |
| TC-MOV-003 | Restrict Player Movement Along the Z-Axis |
| TC-MOV-004 | Verify Gravity and Ground Collision |

## 6. Test Environment

- Unity 6.
- Windows.
- Unity Input System.
- Rigidbody physics.
- PlayerController script.
- Ground Layer configuration.
- Scene: 02-Level1.

## 7. Entry Criteria

- Player movement functionality is implemented.
- Horizontal input actions are configured.
- Player orientation behavior is implemented.
- Rigidbody and ground collision configuration are available.
- Required test cases are defined.
- Test environment is configured.

## 8. Exit Criteria

- All planned test cases have been executed.
- Test results have been recorded.
- No unresolved critical defects remain.
- Test execution evidence is documented.

## 9. References

- REQ-MOV-001 - Player Movement.
- Player Movement Test Report.
- Unity Input System documentation.
- Unity Rigidbody documentation.