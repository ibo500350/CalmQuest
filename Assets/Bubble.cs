using UnityEngine;

public class Bubble : MonoBehaviour
{
    public float floatSpeed = 1f;
    public float maxY = 5f;

    void Update()
    {
        transform.Translate(Vector3.up * floatSpeed * Time.deltaTime);
        if (transform.position.y > maxY)
            Destroy(gameObject);
    }

    public void Pop()
    {
        // Play sound/particle here
        Destroy(gameObject);
        Debug.Log("popped");
    }
}
