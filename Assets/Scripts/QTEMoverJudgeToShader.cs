using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class QTEJudgeToShader : MonoBehaviour
{
    [Header("Refs")]
    public QTEJudge judge;

    [Tooltip("0=UV.x(横), 1=UV.y(竖)")]
    [Range(0, 1)] public int axis = 1;

    [Tooltip("每帧同步")]
    public bool syncEveryFrame = false;

    private SpriteRenderer _sr;
    private MaterialPropertyBlock _mpb;

    // Graph属性名
    static readonly int AxisID = Shader.PropertyToID("_Axis");
    static readonly int T1ID = Shader.PropertyToID("_T1");
    static readonly int T2ID = Shader.PropertyToID("_T2");
    static readonly int T3ID = Shader.PropertyToID("_T3");
    static readonly int c0ID = Shader.PropertyToID("_c0");
    static readonly int c1ID = Shader.PropertyToID("_c1");
    static readonly int c2ID = Shader.PropertyToID("_c2");
    static readonly int c3ID = Shader.PropertyToID("_c3");

    void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
        _mpb = new MaterialPropertyBlock();
    }

    void Start()
    {
        ApplyFromJudge();
    }

    void LateUpdate()
    {
        if (syncEveryFrame)
            ApplyFromJudge();
    }

    [ContextMenu("Apply From Judge")]
    public void ApplyFromJudge()
    {
        if (judge == null || judge.zones == null || judge.zones.Length < 4)
        {
            Debug.LogWarning("[QTEBarGraphSync] Need judge.zones length >= 4 (C0~C3).");
            return;
        }

        // 假设 zones 顺序固定：White, Green, Orange, Red
        var z0 = judge.zones[0];
        var z1 = judge.zones[1];
        var z2 = judge.zones[2];
        var z3 = judge.zones[3];

        // 阈值用每段的max作为切分点
        float t1 = Mathf.Clamp01(z0.max);
        float t2 = Mathf.Clamp01(z1.max);
        float t3 = Mathf.Clamp01(z2.max);

        // 防止用户填错导致阈值乱序
        if (!(t1 <= t2 && t2 <= t3))
        {
            // 尽量自救：排序（保留大致意图）
            float[] ts = { t1, t2, t3 };
            System.Array.Sort(ts);
            t1 = ts[0]; t2 = ts[1]; t3 = ts[2];
        }

        _sr.GetPropertyBlock(_mpb);

        _mpb.SetFloat(AxisID, axis);
        _mpb.SetFloat(T1ID, t1);
        _mpb.SetFloat(T2ID, t2);
        _mpb.SetFloat(T3ID, t3);

        _mpb.SetColor(c0ID, z0.color);
        _mpb.SetColor(c1ID, z1.color);
        _mpb.SetColor(c2ID, z2.color);
        _mpb.SetColor(c3ID, z3.color);

        _sr.SetPropertyBlock(_mpb);
    }
}
