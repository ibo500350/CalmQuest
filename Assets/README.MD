CalmQuest – Bubble Game Prototype
Overview
CalmQuest is an interactive game prototype built in Unity that uses a webcam to track hand motion and interact with on-screen bubbles. The project currently features:
A main menu with Start and Exit buttons.
A bubble game scene where bubbles float upward and can be popped by hand movement.
Hand-tracking using webcam motion detection to control a virtual "hand" in the game.
Smooth bubble spawning with a maximum number of bubbles on-screen at a time.
Debug logs to confirm bubble pops.
Features Implemented
Main Menu
Start button → loads the bubble game scene.
Exit button → closes the application (or stops play mode in the Unity Editor).
Button hover effects with color changes.
Title text and background styling.
Bubble Game
Bubbles spawn randomly around the camera feed area.
Maximum bubbles limit enforced.
Bubbles float upward and are destroyed when popped or when exceeding a maximum Y position.
Hand tracking allows interaction with bubbles, popping them when the tracked hand overlaps.
Debug messages show which bubbles have been popped.
Hand Tracking
Hand movement is approximated using simple motion detection from webcam input.
Smooth movement implemented with a configurable smoothing factor.
Collision detection between the virtual hand and bubbles triggers bubble pops.
Technical Details
Unity Version: [Insert your Unity version here]
Programming Language: C#
Key Scripts:
StartMenuController.cs – handles main menu button actions.
Bubble.cs – manages individual bubble behavior.
BubbleManager.cs – spawns bubbles within the game scene.
webcam.cs – captures webcam feed and displays it on a 2D Quad.
HandTracker.cs – tracks motion and handles bubble collisions.
Next Steps (Planned)
Integrate emotion detection using MoodMe SDK for future game modes.
Polish hand-tracking for smoother motion across the screen.
Add additional games and link them to the main menu.
Implement scoring, levels, and enhanced UI feedback.
How to Run
Open the project in Unity.
Ensure SampleScene (bubble game) and main menu scene are added in Build Settings.
Press Play in the Editor or build the project to test.
Use the main menu to start the bubble game.
