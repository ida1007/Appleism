using UnityEngine;

public class BiteEvaluate : MonoBehaviour
{
    [Header("Scene target (standard answer)")]
    public Transform target;      // 场景里放的标准物体：位置/大小/旋转
    public ScoreUI scoreUI;

    [Header("Tolerance (world units / degrees)")]
    public float maxPosError = 0.5f;     // 世界单位：越大越容易得高分
    public float maxScaleRelError = 0.5f; // 相对误差：0.5 = 允许±50%
    public float maxRotErrorDeg = 30f;   // 允许旋转误差（不需要可设很大或权重=0）

    [Header("Weights")]
    [Range(0f, 1f)] public float wPos = 0.7f;
    [Range(0f, 1f)] public float wScale = 0.3f;
    [Range(0f, 1f)] public float wRot = 0.0f;

    void Awake()
    {
        if (target == null)
            Debug.LogError("[BiteEvaluate] Please assign 'target' in Inspector (a scene object).");
        if (scoreUI == null)
            Debug.LogError("[BiteEvaluate] Please assign 'scoreUI' in Inspector.");
    }

    /// <summary>
    /// 在你每次 Instantiate 咬痕后调用这个，就会重新算分并显示
    /// </summary>
    public float EvaluateAndShow(Transform bite)
    {
        if (target == null || bite == null) return 0f;

        float score = Evaluate(bite, target);
        scoreUI.Show(score);
        return score;
    }

    float Evaluate(Transform bite, Transform target)
    {
        // 1) Position score (0~1)
        float d = Vector2.Distance(bite.position, target.position);
        float pos01 = 1f - Mathf.Clamp01(d / Mathf.Max(0.0001f, maxPosError));

        // 2) Scale score (0~1) - relative error
        float biteS = bite.localScale.x;      // 等比缩放用x即可
        float targetS = target.localScale.x;
        float relErr = Mathf.Abs(biteS - targetS) / Mathf.Max(0.0001f, targetS);
        float scale01 = 1f - Mathf.Clamp01(relErr / Mathf.Max(0.0001f, maxScaleRelError));

        // 3) Rotation score (0~1)
        float ang = Mathf.Abs(Mathf.DeltaAngle(bite.eulerAngles.z, target.eulerAngles.z));
        float rot01 = 1f - Mathf.Clamp01(ang / Mathf.Max(0.0001f, maxRotErrorDeg));

        // 4) Weighted sum
        float wSum = Mathf.Max(0.0001f, wPos + wScale + wRot);
        float total01 = (pos01 * wPos + scale01 * wScale + rot01 * wRot) / wSum;

        return total01 * 100f;
    }
}
