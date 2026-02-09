using UnityEngine;

public class FallingApple : MonoBehaviour
{
    public bool Landed;

    [Tooltip("Ground Layer")]
    public LayerMask groundLayers;

    void OnCollisionEnter2D(Collision2D col)
    {
        // µÿ√ÊºÏ≤‚
        int otherLayer = col.collider.gameObject.layer;
        if (((1 << otherLayer) & groundLayers.value) != 0)
        {
            Landed = true;
        }
    }
}
