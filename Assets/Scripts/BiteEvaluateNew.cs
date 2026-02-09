using System.Collections.Generic;
using UnityEngine;

public class BiteEvaluateNew : MonoBehaviour
{
    [Header("Assign")]
    public Transform target;     // 标准答案（SpriteMask 的 Transform）
    public ScoreUI scoreUI;

    [Header("Circle size from scale")]
    [Tooltip("当 localScale=1 时，圆的“直径”对应多少世界单位。默认 1。")]
    public float baseDiameterWorld = 1f;

    [Header("Scoring")]
    [Range(0f, 2f)] public float extraPenalty = 0.6f;
    [Range(0f, 1f)] public float overlapFix = 0.8f; // 越大越抑制“重复叠加刷分”

    struct Circle { public Vector2 c; public float r; }

    Vector2 targetC;
    float targetR;
    double targetArea;

    readonly List<Circle> bites = new List<Circle>();

    void Awake()
    {
        if (target == null) Debug.LogError("[BiteEvaluateNew] Please assign target.");
        if (scoreUI == null) Debug.LogError("[BiteEvaluateNew] Please assign scoreUI.");

        CacheTarget();
        scoreUI?.Show(0f);

        // 方便你确认：target scale=1.89 时半径应为 0.945（当 baseDiameterWorld=1）
        Debug.Log($"[BiteEvaluateNew] Target lossyScale.x={target.lossyScale.x:F3}, baseDiameterWorld={baseDiameterWorld:F3}, targetR={targetR:F3}");
    }

    void CacheTarget()
    {
        targetC = target.position;
        targetR = GetRadiusFromScale(target);
        targetArea = Mathf.PI * targetR * targetR;
    }

    float GetRadiusFromScale(Transform t)
    {
        // 等比缩放：用 x 即可
        float s = Mathf.Abs(t.lossyScale.x);
        return 0.5f * baseDiameterWorld * s;
    }

    /// <summary>
    /// 你 Instantiate 出一个 bite 后调用：传 Transform 就行（不需要 SpriteMask）
    /// </summary>
    public float AddBite(Transform bite)
    {
        if (bite == null) return GetAndShow();

        bites.Add(new Circle
        {
            c = bite.position,
            r = GetRadiusFromScale(bite)
        });

        return GetAndShow();
    }

    public void ResetEvaluate()
    {
        bites.Clear();
        scoreUI?.Show(0f);
    }

    /// <summary>
    /// 如果 target 会在运行中改变位置/缩放，调用这个重建基准
    /// </summary>
    public void RebuildTarget()
    {
        CacheTarget();
        bites.Clear();
        scoreUI?.Show(0f);
    }

    float GetAndShow()
    {
        float score = ComputeScore01() * 100f;
        scoreUI?.Show(score);
        return score;
    }

    float ComputeScore01()
    {
        if (targetArea <= 1e-9) return 0f;
        if (bites.Count == 0) return 0f;

        // 1) 覆盖近似：Σ(bite∩target) - overlapFix*Σ(两bite重叠 * 在target内的比例近似)
        double sumIn = 0.0;
        for (int i = 0; i < bites.Count; i++)
            sumIn += CircleIntersectArea(bites[i].c, bites[i].r, targetC, targetR);

        double overlapInTarget = 0.0;
        for (int i = 0; i < bites.Count; i++)
        {
            for (int j = i + 1; j < bites.Count; j++)
            {
                double ov = CircleIntersectArea(bites[i].c, bites[i].r, bites[j].c, bites[j].r);
                if (ov <= 0) continue;

                // 估算这段重叠有多少落在 target 内：
                // 用“各自在target内比例”的平均值做权重（工程近似，效果很直觉）
                double ai = CircleIntersectArea(bites[i].c, bites[i].r, targetC, targetR);
                double aj = CircleIntersectArea(bites[j].c, bites[j].r, targetC, targetR);
                double bi = Mathf.PI * bites[i].r * bites[i].r;
                double bj = Mathf.PI * bites[j].r * bites[j].r;

                double pi = bi > 1e-9 ? Mathf.Clamp01((float)(ai / bi)) : 0.0;
                double pj = bj > 1e-9 ? Mathf.Clamp01((float)(aj / bj)) : 0.0;

                overlapInTarget += ov * 0.5 * (pi + pj);
            }
        }

        double covered = sumIn - overlapFix * overlapInTarget;
        covered = System.Math.Max(0.0, System.Math.Min(covered, targetArea));
        double coverage01 = covered / targetArea;

        // 2) 越界面积：Σ(bite面积 - bite∩target)
        double extra = 0.0;
        for (int i = 0; i < bites.Count; i++)
        {
            double bi = Mathf.PI * bites[i].r * bites[i].r;
            double ai = CircleIntersectArea(bites[i].c, bites[i].r, targetC, targetR);
            extra += System.Math.Max(0.0, bi - ai);
        }
        double extra01 = extra / targetArea;

        double s = coverage01 - extraPenalty * extra01;
        return Mathf.Clamp01((float)s);
    }

    // 两圆相交面积（精确公式）
    static double CircleIntersectArea(Vector2 c0, float r0, Vector2 c1, float r1)
    {
        double d = Vector2.Distance(c0, c1);
        double R = r0, r = r1;

        if (d >= R + r) return 0.0;
        if (d <= System.Math.Abs(R - r))
        {
            double rr = System.Math.Min(R, r);
            return System.Math.PI * rr * rr;
        }

        double alpha = 2.0 * System.Math.Acos((R * R + d * d - r * r) / (2.0 * R * d));
        double beta = 2.0 * System.Math.Acos((r * r + d * d - R * R) / (2.0 * r * d));

        double area1 = 0.5 * R * R * (alpha - System.Math.Sin(alpha));
        double area2 = 0.5 * r * r * (beta - System.Math.Sin(beta));
        return area1 + area2;
    }
}
