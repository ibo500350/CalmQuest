using UnityEngine;

public class MotionDetector : MonoBehaviour
{
    public webcam cameraFeed;          // Your webcam script
    public GameObject webcamPanel;     // Drag your Quad here
    public float motionThreshold = 5000f;
    public float detectionRadius = 0.5f;

    private Color32[] previousFrame;

    void Update()
    {
        if (cameraFeed == null || cameraFeed.webcamTexture == null)
            return;

        WebCamTexture camTex = cameraFeed.webcamTexture;
        if (!camTex.isPlaying) return;

        Color32[] currentFrame = camTex.GetPixels32();

        if (previousFrame == null || previousFrame.Length != currentFrame.Length)
        {
            previousFrame = currentFrame;
            return;
        }

        Vector2? motionCenter = null;
        float motionSum = 0f;
        int count = 0;

        for (int i = 0; i < currentFrame.Length && i < previousFrame.Length; i += 10)
        {
            int diff = Mathf.Abs(currentFrame[i].r - previousFrame[i].r) +
                       Mathf.Abs(currentFrame[i].g - previousFrame[i].g) +
                       Mathf.Abs(currentFrame[i].b - previousFrame[i].b);

            if (diff > 30)
            {
                int x = i % camTex.width;
                int y = i / camTex.width;

                motionCenter = motionCenter.HasValue ? (motionCenter.Value + new Vector2(x, y)) : new Vector2(x, y);
                count++;
                motionSum += diff;
            }
        }

        if (count > 0)
            motionCenter /= count;

if (motionCenter.HasValue && motionSum > motionThreshold)
{
    // Quad size in world units
    Vector3 quadSize = webcamPanel.transform.localScale;

    // Map pixel coords (0..width, 0..height) to Quad local coords (-width/2 .. width/2)
    float localX = (motionCenter.Value.x / camTex.width - 0.5f) * quadSize.x;
    float localY = (motionCenter.Value.y / camTex.height - 0.5f) * quadSize.y;

    // Position slightly in front of Quad
    Vector3 motionWorldPos = webcamPanel.transform.position + new Vector3(localX, localY, -0.1f);

    // Optional: debug sphere
    GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
    sphere.transform.position = motionWorldPos;
    sphere.transform.localScale = Vector3.one * 0.1f;
    Destroy(sphere, 0.1f);

    // Check bubbles
    foreach (Bubble bubble in FindObjectsOfType<Bubble>())
    {
        // Make sure your bubbles spawn in front of Quad with similar z offset
        if (Vector3.Distance(bubble.transform.position, motionWorldPos) < detectionRadius)
        {
            bubble.Pop();
        }
    }
}



        previousFrame = currentFrame;
    }
}
