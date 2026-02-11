using UnityEngine;

public class FallingApple : MonoBehaviour
{
    public bool Landed;

    [Tooltip("Ground Layer")]
    public LayerMask groundLayers;

    void OnEnable()
    {
        Landed = false; // 生成重置
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        // 地面检测
        int otherLayer = col.collider.gameObject.layer;
        if (((1 << otherLayer) & groundLayers.value) != 0)
        {
            Landed = true;
        }
    }
}
