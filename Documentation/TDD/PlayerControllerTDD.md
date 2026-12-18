# Player Controller - Technical Design Document

## 1. General Information

| Field | Value |
|---|---|
| Project | Crazed Potato |
| Document | Player Controller - Technical Design Document |
| Version | 1.0 |
| Engine | Unity 6 |
| Programming Language | C# |
| Input System | Unity Input System |
| Physics System | Unity Rigidbody |
| Main Script | PlayerController.cs |
| Status | Implemented |

## 2. System Overview

The Player Controller system manages the player's movement and jump behavior.

It is responsible for:

- Horizontal player movement.
- Visual orientation based on movement direction.
- Gravity and ground interaction.
- Initial jump execution.
- Double jump functionality.
- Jump availability management.
- Ground detection and jump restoration.

The system uses Unity's Input System to receive player input and Rigidbody physics to control movement and jumping.

## 3. Architecture and Components

### 3.1 GameObject Hierarchy

The Player GameObject uses the following hierarchy:

```text
Player
├── GroundCheck
└── Orientation
    ├── Visuals
    │   └── Potato
    └── RootAttack
```

### 3.2 Player GameObject

The Player GameObject acts as the root object and contains the main components responsible for player behavior and physics.

**Components:**

| Component | Responsibility |
|---|---|
| Rigidbody | Controls the player's physics-based movement and jumping. |
| CapsuleCollider | Defines the player's physical collision boundaries. |
| PlayerInput | Connects the Input Actions Asset to the player. |
| PlayerController | Implements movement, orientation, jump behavior, and ground detection. |

### 3.3 GroundCheck

GroundCheck is a child of the Player GameObject.

Its responsibility is to provide a reference position for ground detection.

It is positioned independently from Orientation so that rotating the player's visual representation does not affect the ground detection position or rotation.

### 3.4 Orientation

Orientation is a child of the Player GameObject.

It controls the visual direction of the player independently from the root object's physics.

The PlayerController changes its local rotation according to the horizontal movement input.

**Child objects:**

| GameObject | Responsibility |
|---|---|
| Visuals | Contains the player's visual representation. |
| Potato | Temporary visual representation of the player. |
| RootAttack | Reserved for the player's root attack functionality. |

### 3.5 Component Relationships

- PlayerInput provides access to the configured input actions.
- PlayerController reads movement and jump input.
- PlayerController modifies the Rigidbody to control horizontal movement and jumping.
- PlayerController updates Orientation to reflect the player's facing direction.
- PlayerController uses GroundCheck and the Ground Layer to determine whether the player is grounded.

## 4. Input System Integration

### 4.1 Input Configuration

The player uses Unity's Input System through the PlayerInput component.

The configured Input Actions are:

| Action | Type | Purpose |
|---|---|---|
| Move | Value (Vector2) | Reads horizontal movement input. |
| Jump | Button | Registers jump input. |

### 4.2 Input References

The PlayerController retrieves the configured actions during initialization:

- `playerInput`: Reference to the PlayerInput component.
- `moveAction`: Reference to the Move action.
- `jumpAction`: Reference to the Jump action.

### 4.3 Input Processing

Input is processed during Update().

- Horizontal movement reads the X component of the Move action.
- Jump input uses WasPressedThisFrame() to detect a new press.
- A jump request is stored in `jumpRequested` and processed during FixedUpdate().

This separates input detection from physics operations.

## 5. Horizontal Movement

### 5.1 Configuration

| Parameter | Type | Default Value | Description |
|---|---|---:|---|
| `speed` | float | 8 | Controls the player's horizontal movement speed. |

The `speed` parameter is serialized, allowing its value to be configured through the Unity Inspector.

### 5.2 Movement Processing

Horizontal movement is processed in `FixedUpdate()` using the Rigidbody component.

The horizontal velocity is calculated as:

`horizontalInput * speed`

The Rigidbody's velocity is then assigned as follows:

- **X-axis:** Set according to horizontal input and movement speed.
- **Y-axis:** Preserved to maintain the player's vertical movement and gravity.
- **Z-axis:** Set to zero to prevent movement along the Z-axis.

This approach separates horizontal movement from vertical physics, allowing the Rigidbody to handle jumping and gravity independently.

## 6. Player Orientation

### 6.1 Configuration

The `orientation` field references a Transform assigned through the Unity Inspector.

It represents the visual orientation container of the player and is independent of the Rigidbody's physics rotation.

### 6.2 Orientation Processing

The `UpdateOrientation()` method updates the local rotation of the `orientation` Transform according to the horizontal input:

| Horizontal Input | Y Rotation | Result |
|---|---:|---|
| Less than 0 | 180° | Faces left |
| Greater than 0 | 0° | Faces right |
| Equal to 0 | No change | Maintains previous orientation |

Orientation is updated in `Update()` after reading the movement input.

The rotation is applied only to the visual hierarchy, leaving the player's root Rigidbody and ground detection unaffected.

## 7. Jump System

### 7.1 Configuration

| Parameter | Type | Default Value | Description |
|---|---|---:|---|
| `jumpForce` | float | 6.5 | Determines the upward impulse applied when jumping. |
| `fallMultiplier` | float | 2 | Controls the additional gravity applied while the player is descending. |

### 7.2 Jump Input Processing

Jump input is detected in `Update()` using `jumpAction.WasPressedThisFrame()`.

When the input is detected, `jumpRequested` is set to `true`.

The actual jump is processed in `FixedUpdate()` to synchronize physics operations with the physics update cycle.

### 7.3 Jump Execution

When `jumpRequested` is true and a jump is available:

1. The player's vertical velocity is reset to zero.
2. An upward impulse is applied using `Rigidbody.AddForce()` with `ForceMode.Impulse`.
3. The available jump count is decreased.
4. `jumpRequested` is reset to false after processing.

Resetting vertical velocity ensures that the jump starts with a consistent upward impulse, regardless of the player's previous vertical velocity.

### 7.4 Descending Gravity

The `IncreaseGravity()` method applies additional gravity when both conditions are met:

- The player is not grounded.
- The player's vertical velocity is negative.

Additional acceleration is calculated using:

`Physics.gravity * (fallMultiplier - 1)`

The force is applied using `ForceMode.Acceleration`, making it independent of the Rigidbody's mass.

This produces faster descent without increasing gravity during the upward phase of the jump.

## 8. Double Jump System

### 8.1 Configuration

| Parameter | Type | Default Value | Description |
|---|---|---:|---|
| `maxJumps` | int | 2 | Defines the maximum number of jumps available before landing. |

The `jumpsRemaining` variable tracks the number of available jumps.

During initialization, `jumpsRemaining` is set to `Mathf.Max(1, maxJumps)` to ensure at least one jump is available.

### 8.2 Jump Count Management

Each successful jump decreases `jumpsRemaining` by one.

A jump can only be executed when:

`jumpsRemaining > 0`

This prevents the player from exceeding the configured maximum number of jumps.

### 8.3 Jump Restoration

The available jumps are restored when the player transitions from an airborne state to a grounded state.

The transition is detected by comparing the current grounded state (`isGrounded`) with the previous physics update state (`wasGrounded`).

When the player lands:

`jumpsRemaining = Mathf.Max(1, maxJumps)`

This restores the available jumps without requiring the player to remain on the ground for multiple physics updates.

## 9. Ground Detection

### 9.1 Configuration

| Parameter | Type | Description |
|---|---|---|
| `groundCheck` | Transform | Defines the position of the ground detection area. |
| `groundCheckSize` | Vector3 | Defines the dimensions of the detection box. |
| `groundLayer` | LayerMask | Specifies which layers can be detected as ground. |

### 9.2 Detection Method

Ground detection is performed by the `CheckGround()` method using `Physics.CheckBox()`.

The method checks whether the configured box overlaps any collider belonging to the specified `groundLayer`.

The detection uses:

- `groundCheck.position` as the box center.
- `groundCheckSize / 2` as the box half-extents.
- `groundCheck.rotation` as the box orientation.
- `groundLayer` as the layer filter.

The result is stored in `isGrounded`.

### 9.3 Execution

`CheckGround()` is called at the beginning of `FixedUpdate()`.

The resulting grounded state is used by the jump restoration logic and the additional gravity system.

## 10. Physics Configuration

### 10.1 Rigidbody Settings

The Player GameObject uses a Rigidbody component with the following configuration:

| Property | Value | Purpose |
|---|---|---|
| Use Gravity | Enabled | Enables Unity's gravity simulation. |
| Is Kinematic | Disabled | Allows physics forces and collisions to affect the player. |
| Freeze Position Z | Enabled | Restricts movement along the Z-axis. |
| Freeze Rotation X | Enabled | Prevents rotation around the X-axis. |
| Freeze Rotation Y | Enabled | Prevents rotation around the Y-axis. |
| Freeze Rotation Z | Enabled | Prevents rotation around the Z-axis. |
| Mass | 1 | Defines the Rigidbody's mass. |

### 10.2 Collider Configuration

The Player GameObject uses a Capsule Collider to define its physical collision boundaries.

The collider allows the player to interact with ground surfaces and other physical objects in the scene.

### 10.3 Physics and Visual Separation

The Rigidbody and Capsule Collider are attached to the Player root GameObject.

The visual orientation is handled separately by the `Orientation` child Transform.

This separation prevents visual direction changes from affecting the player's physical rotation or ground detection configuration.