using UnityEngine;

public class BubbleManager : MonoBehaviour
{
    public GameObject bubblePrefab;
    public GameObject webcamPanel;
    public int maxBubbles = 5;
    public float spawnInterval = 2f;

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval && transform.childCount < maxBubbles)
        {
            SpawnBubble();
            timer = 0f;
        }
    }

    void SpawnBubble()
    {
        Vector3 panelPos = webcamPanel.transform.position;
        Vector3 panelScale = webcamPanel.transform.localScale;

        Vector3 bubblePos = panelPos + new Vector3(
            Random.Range(-panelScale.x / 2f, panelScale.x / 2f),
            Random.Range(-panelScale.y / 2f, panelScale.y / 2f),
            panelPos.z - 0.1f // same Z as HandCollider
        );

        Instantiate(bubblePrefab, bubblePos, Quaternion.identity, transform);
    }
}
