using UnityEngine;
using System.Collections.Generic;

public class HandTracker : MonoBehaviour
{
    public webcam cameraFeed;
    public GameObject webcamPanel;
    public float zOffset = -0.1f;
    public float collisionRadius = 0.5f;
    public int sampleStep = 10;

    [Range(0f, 1f)] public float smoothing = 0.08f;

    [Header("Motion Filtering")]
    [Tooltip("Minimum pixel colour change to count as motion")]
    public int motionThreshold = 60;

    [Tooltip("Minimum number of motion pixels required to move the tracker")]
    public int minMotionPixels = 40;

    [Tooltip("How far apart pixels can be (in pixels) and still count as the same blob")]
    public float blobMergeRadius = 80f;

    private Color32[] previousFrame;
    private Vector3 smoothedPosition;
    private bool hasPosition = false;

    void Update()
    {
        if (cameraFeed == null || cameraFeed.webcamTexture == null) return;
        WebCamTexture camTex = cameraFeed.webcamTexture;
        if (!camTex.isPlaying) return;

        Color32[] currentFrame = camTex.GetPixels32();

        if (previousFrame == null || previousFrame.Length != currentFrame.Length)
        {
            previousFrame = currentFrame;
            return;
        }

        //  Collect motion pixels 
        List<Vector2> motionPixels = new List<Vector2>();

        for (int i = 0; i < currentFrame.Length; i += sampleStep)
        {
            int diff = Mathf.Abs(currentFrame[i].r - previousFrame[i].r)
                     + Mathf.Abs(currentFrame[i].g - previousFrame[i].g)
                     + Mathf.Abs(currentFrame[i].b - previousFrame[i].b);

            if (diff > motionThreshold)
            {
                int x = i % camTex.width;
                int y = i / camTex.width;
                motionPixels.Add(new Vector2(x, y));
            }
        }

        //  Find the largest blob 
        // Not enough motion to be a real hand,nignore it
        if (motionPixels.Count < minMotionPixels)
        {
            previousFrame = currentFrame;
            return;
        }

        Vector2 bestBlobCenter = FindLargestBlob(motionPixels);

        // Map to world position
        Vector3 panelScale = webcamPanel.transform.localScale;

        // Mirror X so movement feels natural (sstill cant get it working, image output is still mirrored, was supposed to mirror it so output is normal looking)
        float localX = (1f - bestBlobCenter.x / camTex.width - 0.5f) * panelScale.x;
        float localY = (bestBlobCenter.y / camTex.height - 0.5f) * panelScale.y;

        Vector3 targetPos = webcamPanel.transform.position + new Vector3(localX, localY, zOffset);

        // Smooth the position
        if (!hasPosition)
        {
            smoothedPosition = targetPos;
            hasPosition = true;
        }

        smoothedPosition = Vector3.Lerp(smoothedPosition, targetPos, smoothing);
        transform.position = smoothedPosition;

        // Check bubble collisions
        foreach (Bubble bubble in FindObjectsOfType<Bubble>())
        {
            if (Vector3.Distance(transform.position, bubble.transform.position) < collisionRadius)
                bubble.Pop();
        }

        previousFrame = currentFrame;
    }

    // Groups motion pixels into blobs and returns the centre of the largest one
    Vector2 FindLargestBlob(List<Vector2> points)
    {
        List<List<Vector2>> blobs = new List<List<Vector2>>();

        foreach (Vector2 point in points)
        {
            List<Vector2> closestBlob = null;
            float closestDist = float.MaxValue;

            foreach (List<Vector2> blob in blobs)
            {
                // Compare against the blob's current centroid
                Vector2 centroid = GetCentroid(blob);
                float dist = Vector2.Distance(point, centroid);
                if (dist < blobMergeRadius && dist < closestDist)
                {
                    closestDist = dist;
                    closestBlob = blob;
                }
            }

            if (closestBlob != null)
                closestBlob.Add(point);
            else
                blobs.Add(new List<Vector2> { point });
        }

        // Pick the largest blob
        List<Vector2> largestBlob = null;
        int largestCount = 0;

        foreach (List<Vector2> blob in blobs)
        {
            if (blob.Count > largestCount)
            {
                largestCount = blob.Count;
                largestBlob = blob;
            }
        }

        return GetCentroid(largestBlob);
    }

    Vector2 GetCentroid(List<Vector2> points)
    {
        Vector2 sum = Vector2.zero;
        foreach (Vector2 p in points) sum += p;
        return sum / points.Count;
    }
}