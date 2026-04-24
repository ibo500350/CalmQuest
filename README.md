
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


⚠️ The free version of the MoodMe SDK detects 3 emotions only: Surprised, Sad and Neutral.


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


Known Issues

Barracuda 1.3.2-preview will show a Unity warning when installed via Git URL — this is safe to ignore
The MoodMe free SDK is limited to Surprised, Sad and Neutral emotion detection
Unity 6 may show deprecation warnings related to Barracuda — these do not affect functionality


Project Structure
Assets/
├── Scenes/          # All game scenes
├── Scripts/         # Game manager scripts
├── Sprites/         # Emotion images and UI assets
├── MoodMeBarracuda/ # MoodMe Emotion SDK (do not modify)
Packages/            # Unity package references
ProjectSettings/     # Unity project settings
