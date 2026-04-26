**CalmQuest**

what the project is about:
CalmQuest is a therapy aid tool for children with autism or learning disabilities aged 4-8. the aid features some games for the children to play with supervision from therapists or parents. the games promote healthy learning using tools that help with emotion recognition, dexterity and cognitive aid like with math.




Cloning the Project

Open Terminal (Mac) or Command Prompt (Windows)
Run:

git clone https://github.com/ibo500350/calmquest.git](https://github.com/ibo500350/CalmQuest

Open Unity Hub
Click Add → Add project from disk
Navigate to the cloned CalmQuest folder and select it
Make sure Unity 6000.3.2f1 is selected as the editor version
Click Open

more help downloading / setting up the project: https://learn.unity.com/course/collaborate-with-github-desktop/tutorial/clone-a-unity-project-from-github?version=6.2


Package Setup
After opening the project you will see errors in the Console. This is expected — follow the steps below to resolve them.
1. Install Burst

Go to Window → Package Manager
Select Unity Registry from the dropdown
Search for Burst
Click Install

2. Install Barracuda
Barracuda is not available in the standard Unity Registry for Unity 6 and must be installed via Git URL.

Go to Window → Package Manager
Click the + button at the top left
Select Add package from git URL


Enter exactly:

com.unity.barracuda@1.3.2-preview

Click Add
Unity will show a warning about the package, click Continue

3. Install TextMeshPro

Go to Window → Package Manager
Select Unity Registry
Search for TextMeshPro
Click Install
When prompted, click Import TMP Essentials


MoodMe SDK Setup
The MoodMe Barracuda Emotions SDK is included in the project under Assets/MoodMeBarracuda. After installing the packages above:

if there is an error for execution order:
Go to Edit → Project Settings → Script Execution Order
Add the following scripts in this exact order:

ScriptOrderMoodMe.CameraManager100
MoodMe.EmotionsManager150
MoodMe.FaceDetector200
MoodMe.ManageEmotionsNetwork300
MoodMe.GetEmotionValue500
MoodMe.MorphController600

Click Apply


The free version of the MoodMe SDK detects 3 emotions only: Surprised, Sad and Neutral.


Scene Setup
The project contains the following scenes located in Assets/Scenes:
MainMenu scene: 
has the ability to access mathGame and HandTrackingBubble game scene, TODO ADD emotion to menu

Math Game

Open MathGame scene
Hit Play to run
No additional setup required

Hand Tracking Bubble Game

Open BubbleGame scene
Ensure your webcam is connected
In the CameraManager GameObject, check the Device Index matches your webcam (usually 0)
Hit Play to run

Emotion Recognition Game

Open EmotionGame scene
Ensure your webcam is connected
The scene uses the MoodMe SDK prefabs — these are pre-configured
In CameraManager, make sure:

Device Index is set to your webcam index (usually 0)
make sure the Video Texture slot is empty (if a video is assigned the webcam will not be used)


In NetworkAgent, make sure:

Face Detector Manager references the NetworkAgent GameObject
Emotion Network Manager references the NetworkAgent GameObject


Hit Play to run


Webcam Notes

The camera feed is mirrored horizontally by default so movement feels natural
If the camera appears black, check that the Video Texture slot on CameraManager is empty
If you have multiple webcams, change the Device Index on CameraManager to switch between them





Core Features Implemented

Math Game — Generates random addition and subtraction questions with multiple choice answers. Wrong answers are disabled on incorrect selection and a new question loads automatically on a correct answer.
Hand Tracking Bubble Game — Uses motion detection via webcam to track the child's hand movements and pop bubbles on screen. Includes blob detection to filter background noise and smooth tracking.
Emotion Recognition Game — Uses the MoodMe Barracuda SDK to detect facial expressions via webcam in real time. Detects Surprised, Sad and Neutral emotions and checks if the child matches the target emotion shown on screen above a confidence threshold. (output is in console for now)
Webcam is working for both games that use them.



Known Limitations / Not Yet Implemented

Emotion game UI not yet built — the emotion recognition game currently logs results to the Console only. A full UI with score display, round timer, feedback messages and ocean theme visuals is planned but not yet implemented.
MoodMe free tier limitation (free asset from unity store) — the free version of the MoodMe SDK detects only 3 emotions (Surprised, Sad, Neutral). Happy, Angry, Disgust and Scared require a paid licence.
Hand tracking is motion-based — the bubble game uses frame difference motion detection rather than true hand skeleton tracking. It can occasionally track background movement if there is significant motion behind the child.
No save system — scores and session results are not saved between sessions. A therapist progress tracking system is planned for a future version.
Single player only — all games are designed for one child at a time.
Barracuda deprecation — Barracuda 1.3.2-preview is deprecated in Unity 6. A future version of the project should migrate to Unity Sentis for long term support.
- no actual artwork or sfx in the game yet, but its planned and wont be difficult to impliment




To test the Emotion Recognition game without a webcam:

Select MoodMeEmotionsManager in the hierarchy
In the Inspector tick Test Mode
Manually drag the emotion sliders (Surprised, Sad, Neutral) above 0.4 to simulate a detection
The Console will log PASS - [Emotion] detected! when the threshold is met

To test the Math Game:

The game generates questions automatically on Play — no input needed
Addition and subtraction questions are randomised each session

To test the Hand Tracking game:

Ensure webcam is connected and running
Wave your hand in front of the camera — the tracker ball should follow the largest region of motion

to test MainMenu:

go to main menu scene and tests the buttons. the respective buttons should take you to the correct game.





Project Structure
Assets/
├── Scenes/          # All game scenes
├── Scripts/         # Game manager scripts
├── Sprites/         # Emotion images and UI assets
├── MoodMeBarracuda/ # MoodMe Emotion SDK (do not modify)
Packages/            # Unity package references
ProjectSettings/     # Unity project settings
