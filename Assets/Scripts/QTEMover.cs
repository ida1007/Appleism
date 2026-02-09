using UnityEngine;

public class QTEMover : MonoBehaviour
{
    [Header("World Refs")]
    public Transform pointer;
    public SpriteRenderer barRenderer;

    [Header("Motion")]
    public float speed = 1.5f;

    public bool IsRunning { get; private set; }
    public bool IsLocked { get; private set; }

    float t;

    void Update()
    {
        if (!IsRunning || IsLocked) return;

        t += Time.deltaTime * speed;

        // PingPong
        float y01 = Mathf.PingPong(t, 1f);
        SetPointerBy01(y01);
    }

    public void StartMove(float startPhase = 0f)
    {
        IsRunning = true;
        IsLocked = false;
        t = startPhase;           // 允许从任意相位开始（可做随机）
        SetPointerBy01(Mathf.PingPong(t, 1f));
    }

    public void StopMove()
    {
        IsRunning = false;
    }

    public void Lock()
    {
        if (!IsRunning || IsLocked) return;
        IsLocked = true;
    }

    /// 获取当前指针在条内的归一化位置
    public float GetPointer01()
    {
        var bounds = barRenderer.bounds;
        return Mathf.InverseLerp(bounds.min.y, bounds.max.y, pointer.position.y);
    }

    void SetPointerBy01(float y01)
    {
        var bounds = barRenderer.bounds;
        Vector3 p = pointer.position;
        p.y = Mathf.Lerp(bounds.min.y, bounds.max.y, y01);
        pointer.position = p;
    }
}
