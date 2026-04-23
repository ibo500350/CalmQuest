using UnityEngine;

public class EmotionGameManager : MonoBehaviour
{
    public MoodMe.EmotionsManager emotionsManager;
    public float threshold = 0.4f;

    void Update()
    {
        if (emotionsManager == null) return;

        if (emotionsManager.Surprised > threshold)
            Debug.Log("PASS - Surprised detected!");

        if (emotionsManager.Sad > threshold)
            Debug.Log("PASS - Sad detected!");

        if (emotionsManager.Neutral > threshold)
            Debug.Log("PASS - Neutral detected!");
    }
}