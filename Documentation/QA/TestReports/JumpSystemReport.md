# Jump System - Test Report

## 1. General Information

| Field | Value |
|---|---|
| Project | Crazed Potato |
| Test Run ID | TR-JMP-001 |
| Test Plan | Jump System - Test Plan |
| Product Version | 1.0.0 |
| Scene | 02-Level1 |
| Feature | Initial Jump and Double Jump |
| Script | PlayerController |
| Engine | Unity 6 |
| Test Environment | Unity 6 - Windows |
| Execution Date | December 15, 2026 |
| Test Type | Functional Testing and Automated Testing |
| Executed By | MonJrz |
| Overall Status | Passed |

## 2. Test Objective

Verify the initial jump, double jump, jump restrictions, jump reset after landing, and input handling behavior.

## 3. Test Environment

- Unity 3D Project.
- Input System: Unity Input System.
- Physics Component: Rigidbody.
- Ground Detection: Physics.CheckBox.
- Test Framework: Unity Test Framework.
- Test Mode: PlayMode.
- Automated Input Simulation: InputTestFixture.

## 4. Test Execution Summary

### Manual Test Execution

Previously executed manual test cases:

| Metric | Result |
|---|---:|
| Total Test Cases | 7 |
| Passed | 7 |
| Failed | 0 |
| Blocked | 0 |
| Not Executed | 0 |
| Pass Rate | 100% |

### Automated Test Execution

| Metric | Result |
|---|---:|
| Total Automated Tests | 2 |
| Passed | 2 |
| Failed | 0 |
| Pass Rate | 100% |

## 5. Test Results

### 5.1 Manual Test Results

| Test Case ID | Test Case / Description | Status |
|---|---|---|
| TC-JMP-001 | Perform Initial Jump | PASSED |
| TC-DJMP-001 | Perform Second Jump While Ascending | PASSED |
| TC-DJMP-002 | Perform Second Jump While Descending | PASSED |
| TC-DJMP-003 | Prevent Third Jump | PASSED |
| TC-DJMP-004 | Restore Jumps After Landing | PASSED |
| TC-DJMP-005 | Prevent Automatic Jump While Holding Input | PASSED |
| TC-DJMP-006 | Jump Again After Input Release | PASSED |

### 5.2 Automated Test Results

| Automated Test | Related Test Case | Expected Result | Actual Result | Status |
|---|---|---|---|---|
| Player_PerformsInitialJump_WhenSpaceIsPressed | TC-JMP-001 | Player performs an initial jump when Space is pressed. | Player achieved positive vertical velocity after the input was processed. | PASSED |
| Player_PreventsThirdJump_BeforeLanding | TC-DJMP-003 | Player cannot perform a third jump before landing. | Player performed two jumps and remained descending after the third jump attempt. | PASSED |

## 6. Automation Implementation

Automated tests were implemented using Unity Test Framework and the Input System testing utilities.

The test architecture includes:

- `PlayerControllerTests.cs`: Contains PlayMode tests for player jump behavior.
- `PlayerTestFactory.cs`: Creates the player and ground objects required by the tests.
- `Player.prefab`: Provides the player configuration used by automated tests.
- `InputTestFixture`: Provides isolated input devices for test execution.

The automated tests use controlled physics conditions and simulated keyboard input to verify player behavior.

## 7. Execution Observations

All manual and automated test cases executed for this feature passed.

The automated tests successfully verified the initial jump and the restriction against performing a third jump before landing.

The third-jump prevention test also verifies that the second jump is successfully performed before attempting the third jump.

## 8. Conclusion

The Jump System passed all executed manual and automated test cases.

The implemented automated tests provide initial regression coverage for the initial jump and double-jump limitation.

**Final Status: PASSED**

## 9. Evidence

Pending evidence:

- Unity Test Runner screenshot showing both automated tests passing.
- Unity Test Runner PlayMode configuration.
- Relevant automated test results XML.

## 10. References

- Jump System Requirements.
- Jump System Test Cases.
- Jump System Test Plan.
- Test Run: TR-JMP-001.
- Test Management Tool: Kiwi TCMS.
- Unity Test Framework documentation.