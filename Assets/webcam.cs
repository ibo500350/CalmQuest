using UnityEngine;

public class webcam : MonoBehaviour
{
    public GameObject panel;
    public WebCamTexture webcamTexture;

    void Start()
    {
        webcamTexture = new WebCamTexture();

        if (panel != null)
        {
            Renderer rend = panel.GetComponent<Renderer>();
            if (rend != null)
            {
                rend.material.mainTexture = webcamTexture;

                // Flip texture horizontally using tiling/offset
                rend.material.mainTextureScale = new Vector2(-1, 1);
                rend.material.mainTextureOffset = new Vector2(1, 0);
            }
        }

        webcamTexture.Play();
    }

    void OnDisable()
    {
        if (webcamTexture != null && webcamTexture.isPlaying)
            webcamTexture.Stop();
    }
}