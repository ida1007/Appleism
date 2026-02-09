using UnityEngine;

public class MouseMove : MonoBehaviour
{
    public float zoomSpeed = 0.1f;
    public float minScale = 0.2f;
    public float maxScale = 3f;

    private Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        Vector3 pos = Input.mousePosition;
        pos.z = Mathf.Abs(cam.transform.position.z);
        Vector3 worldPos = cam.ScreenToWorldPoint(pos);

        worldPos.z = 0;
        transform.position = worldPos;

        float scroll = Input.mouseScrollDelta.y;
        if (scroll != 0)
        {
            Vector3 scale = transform.localScale;
            scale += Vector3.one * scroll * zoomSpeed;

            scale.x = Mathf.Clamp(scale.x, minScale, maxScale);
            scale.y = Mathf.Clamp(scale.y, minScale, maxScale);

            transform.localScale = scale;
        }
    }
}
