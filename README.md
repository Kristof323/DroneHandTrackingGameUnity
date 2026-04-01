Drone Hand Tracking Game – Project Report
Introduction
Drone Hand Tracking Game is a Unity-based drone simulator that demonstrates how gesture-based hand tracking can be used to control a virtual quadcopter in real time.
The report follows a similar structure to an existing Tello Ground Station project document, with sections for motivation, system overview, features, implementation details, results, limitations, future work, and conclusions.[1]
Project Title and Author
•	Title: Drone Hand Tracking Game – Gesture-Controlled Drone Simulator in Unity
•	Author: Kristóf
•	Year: 2026
•	Context: Personal / school project and portfolio piece focusing on real-time control and human–drone interaction.
Motivation and Objectives
The primary motivation behind this project was to explore how modern hand-tracking technology can be combined with a mainstream game engine to create an intuitive way of piloting a drone.
Instead of using only joysticks or keyboard input, the user can move and rotate a virtual drone by simply moving a hand in 3D space, which is more natural and visually impressive during demonstrations.
The main objectives were:
•	Implement a robust, keyboard-controllable drone flight model inside Unity (position, altitude, yaw, and basic physics).
•	Integrate an external hand-tracking pipeline (e.g., Leap Motion–based or similar) that streams hand pose data to Unity over UDP.
•	Design an in-game Options menu that exposes all relevant movement and sensitivity parameters so they can be tuned live, without editing code.
•	Publish the complete project as open-source on GitHub so others can inspect, build upon, or use it as a reference.
System Overview
Logically, the system is split into two major components:
1.	Unity Drone Simulator
o	3D environment with a quadcopter model, checkpoints, HUD, and game logic.
o	Supports both traditional keyboard control and hand-based control modes.
2.	Hand Tracking and Communication Layer
o	A separate hand-tracking application estimates 3D hand position and orientation.
o	This application sends control data via UDP to Unity, where it is interpreted as movement and rotation commands.
Within Unity, the central script is DroneController, which reads input from the keyboard and from the UDP receiver, applies scaling and sensitivity, and then updates the drone’s rigidbody and transform accordingly.
Technologies Used
•	Engine: Unity (2022 LTS family).
•	Language: C# running on Unity’s managed runtime.
•	Hand tracking: External tracker (e.g., Leap Motion pipeline) that outputs hand pose data over the network.
•	Networking: UDP sockets implemented in UdpReceiver.cs to receive control messages from the hand-tracking process.
•	Version control: Git with a public GitHub repository for source code and configuration files.
Architecture and Main Components
DroneController
DroneController is responsible for:
•	Reading movement input from keyboard (WASD), arrow keys, and hand-tracking data.
•	Maintaining separate speed parameters for keyboard control and hand control (move, vertical, rotation, and Z sensitivity).
•	Applying forces or velocity changes to the drone’s rigidbody so that the quadcopter responds smoothly to user input.
The script exposes parameters such as moveSpeed, verticalSpeed, rotateSpeed, handMoveSpeed, handVerticalSpeed, handRotateMultiplier, and handZSensitivity so they can be tuned from the Unity inspector and from the Options menu at runtime.
UdpReceiver
UdpReceiver is a small component that listens on a chosen UDP port and decodes incoming control packets from the hand-tracking application.
It transforms the received data (for example, normalized hand coordinates and rotation) into values that DroneController can consume as input vectors.
This separation makes it possible to develop and debug the hand-tracking pipeline independently from the Unity project and to swap implementations later if desired.
HUD and Game Logic
DroneHUD displays useful information such as speed, altitude (if simulated), frame rate, and checkpoint status, helping the user understand how the drone responds to inputs.
GameManager handles the level logic: starting and ending a run, tracking checkpoints, timing, and any failure or reset conditions.
OptionsMenu – Runtime Configuration
OptionsMenu implements an in-game configuration panel that can be opened with the Escape key.
It uses Unity’s immediate-mode GUI (OnGUI) to draw sliders and buttons that adjust control parameters in real time.
Parameters adjustable in the menu include:
•	Keyboard (WASD) movement speed.
•	Keyboard vertical speed.
•	Keyboard rotation speed.
•	Hand-based move speed (handMoveSpeed).
•	Hand-based vertical speed (handVerticalSpeed).
•	Hand rotation multiplier (handRotateMultiplier).
•	Hand Z-axis sensitivity (handZSensitivity).
The standard baseline values for hand control are:
•	handMoveSpeed = 45
•	handVerticalSpeed = 45
•	handRotateMultiplier = 9
•	handZSensitivity = 5
These defaults are applied when the game starts and restored by the Reset button, ensuring that the player can always return to a known-good configuration.
Control Modes
The project supports three practical control modes:
1.	Keyboard Control (WASD + Arrow Keys)
o	WASD: forward/backward and lateral motion.
o	Arrow keys: altitude changes (up/down) and yaw rotation (left/right).
o	Works even without any hand-tracking system connected, acting as a safe fallback.
2.	Hand-Based Control
o	Hand position in X and Y controls horizontal and vertical movement of the drone.
o	Hand distance from the sensor (Z axis) is mapped to forward and backward motion, scaled by handZSensitivity.
o	Hand or wrist rotation is mapped to yaw rotation using handRotateMultiplier.
3.	Hybrid / Fallback Behaviour
o	If valid hand-tracking data is not available (for example, the hand leaves the field of view), the system can fall back to keyboard input so the drone remains controllable.
o	Mode switching clears or clamps movement vectors to avoid “stuck” movement commands.
Implementation Highlights
Some notable implementation aspects include:
•	Runtime tunability: Almost all control-sensitive parameters are configurable through the Options menu, allowing quick experimentation during testing sessions.
•	Separation of concerns: Drone physics, hand-tracking input, HUD rendering, and configuration UI are split across dedicated scripts, keeping each component focused and easier to maintain.
•	Network-based hand input: By using UDP instead of tight in-process coupling, the system supports external tracking programs written in other languages or frameworks.
Results
From a functional perspective, the project achieved the original goals:
•	A stable Unity scene with a controllable quadcopter and a simple but effective environment was implemented.
•	The drone can be piloted reliably with keyboard controls, which serve as both a baseline and a safety fallback during experiments.
•	Hand-based control works and feels intuitive after some practice, giving the impression of “grabbing” and steering the drone in space rather than driving it with buttons.
•	The runtime Options menu significantly accelerates tuning and debugging, since sensitivities and speed values can be changed on the fly without recompiling or restarting the game.
•	The complete project is available on GitHub as a public repository, making it easy to share with classmates, teachers, and other developers.
Limitations and Challenges
During development, several challenges and limitations became apparent:
•	Noisy hand input: Real-world hand-tracking data is not perfectly stable; small jitters can lead to visible shaking of the drone unless filtered or smoothed.
•	Coordinate calibration: Mapping the hand-tracking coordinate system into Unity world space requires careful scaling and offsetting to obtain a comfortable control range.
•	Mode switching safety: When switching between hand-based and keyboard control, care must be taken to reset velocities and input states so the drone does not continue moving unexpectedly.
•	Simulation-only stage: The current version is a pure simulator; integration with an actual physical drone (such as a Tello) would require additional work on networking, safety constraints, and real-world testing.[1]
Obtaining and Running the Project
The source code is hosted in a public GitHub repository:
•	Repository: https://github.com/Kristof323/DroneHandTrackingGameUnity
To build and run the simulator:
1.	Install Git on Windows if it is not already installed.
2.	Clone the repository:
git clone https://github.com/Kristof323/DroneHandTrackingGameUnity.git

3.	Open Unity Hub and add the cloned project folder.
4.	Open the project using a compatible Unity 2022 LTS version.
5.	Load the main scene (for example, SampleScene.unity or the drone demo scene).
6.	Press Play and test keyboard control first; then enable the external hand-tracking pipeline and verify that UDP data is received by UdpReceiver.
If the hand-tracking program runs as a separate Python or C/C++ application, its IP address and port must match the configuration in the Unity script so that the simulator can receive data correctly.
Future Work
There are several promising directions for extending the project:
•	Real Drone Integration
o	Translate Unity control outputs into actual drone SDK commands (e.g., Tello SDK) and test with a physical quadcopter.
o	Implement additional safety mechanisms such as geofencing, maximum tilt/altitude limits, and emergency stop bindings inspired by existing ground station designs.[1]
•	Improved Filtering and Control
o	Apply low-pass or Kalman filters to smooth the hand pose before converting it into movement commands.
o	Replace simple scaling with a full PID controller for position and velocity control.
•	Gesture-Based Commands
o	Define static gestures for high-level commands such as arming, takeoff, landing, or mode switching.
o	Use rule-based classification of finger extension states, similar to how other hand-tracking systems distinguish gestures like “thumbs up” and “thumbs down.”[1]
•	User Interface Enhancements
o	Expand the HUD with more telemetry-style information (distance from origin, lap times, virtual battery).
o	Add a guided calibration wizard for mapping hand pose to drone motion ranges.
•	Multiplayer and Game Modes
o	Multiple players with multiple drones in the same scene.
o	Race modes with checkpoints, timers, and leaderboards.
Conclusion
Drone Hand Tracking Game demonstrates that combining hand-tracking technology with Unity makes it possible to build an intuitive and visually engaging drone control experience.
The modular structure – with separate components for drone physics, UDP input, HUD, and configuration – makes the project easy to extend towards real-drone experiments or more advanced game mechanics.
By publishing the project on GitHub, the work becomes a reusable reference and a starting point for other students and developers who want to explore gesture-based control of drones or robots, building on ideas similar to more advanced ground station systems.
