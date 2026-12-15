# Jump System - Test Plan

## 1. General Information

| Field | Value |
|---|---|
| Project | Crazed Potato |
| Test Plan ID | TP-JMP-001 |
| Feature | Jump System |
| Product Version | 1.0.0 |
| Engine | Unity 6 |
| Test Environment | Unity 6 - Windows |
| Test Type | Functional Testing |
| Test Approach | Manual and Automated Testing |
| Status | Executed |

## 2. Test Objectives

Verify that the player can perform an initial jump and a configurable number of additional jumps while airborne.

Verify that jump restrictions, landing detection, jump restoration, and input handling behave according to the defined acceptance criteria.

## 3. Scope

### In Scope

- Initial jump from the ground.
- Double jump while ascending.
- Double jump while descending.
- Prevention of additional jumps beyond the configured limit.
- Jump restoration after landing.
- Jump input release requirements.
- Prevention of automatic repeated jumps while holding the input.

### Out of Scope

- Jump animations.
- Audio feedback.
- Variable jump height.
- Environmental interactions affecting jump behavior.

## 4. Test Strategy

### Manual Testing

Manual tests verify player behavior through direct gameplay and keyboard input.

### Automated Testing

PlayMode tests use Unity Test Framework and Input System test utilities to simulate keyboard input and verify Rigidbody behavior under controlled physics conditions.

## 5. Test Cases

| Test Case ID | Description |
|---|---|
| TC-JMP-001 | Perform Initial Jump |
| TC-DJMP-001 | Perform Second Jump While Ascending |
| TC-DJMP-002 | Perform Second Jump While Descending |
| TC-DJMP-003 | Prevent Third Jump |
| TC-DJMP-004 | Restore Jumps After Landing |
| TC-DJMP-005 | Prevent Automatic Jump While Holding Input |
| TC-DJMP-006 | Jump Again After Input Release |

## 6. Test Environment

- Unity 6.
- Windows.
- Unity Input System.
- Rigidbody physics.
- Ground Layer configuration.
- Unity Test Framework for automated PlayMode tests.

## 7. Entry Criteria

- Player movement and initial jump functionality are implemented.
- Double jump functionality is implemented.
- Required test cases are defined.
- Test environment is configured.

## 8. Exit Criteria

- All planned test cases have been executed.
- Test results have been recorded.
- No unresolved critical defects remain.
- Automated test results are saved as evidence.

## 9. References

- REQ-JMP-001 - Jump Action.
- REQ-DJMP-001 - Double Jump.
- Jump System Test Report.
- Unity Test Framework documentation.