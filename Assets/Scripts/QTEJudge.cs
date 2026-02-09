using System;
using UnityEngine;

public class QTEJudge : MonoBehaviour
{
    [Header("Refs")]
    public QTEMover mover;

    [Header("Input")]
    public KeyCode lockKey = KeyCode.Space;

    [Header("Zones (0~1) - per QTE instance")]
    public QTEZone[] zones = new QTEZone[]
    {
        new QTEZone{ result = QTEResult.White,  min = 0.00f, max = 0.20f },
        new QTEZone{ result = QTEResult.Green,  min = 0.20f, max = 0.60f },
        new QTEZone{ result = QTEResult.Orange, min = 0.60f, max = 0.85f },
        new QTEZone{ result = QTEResult.Red,    min = 0.85f, max = 1.00f },
    };

    public event Action<QTEResult, float> OnResult;

    void Start()
    {
        if (mover != null)
            mover.StartMove(UnityEngine.Random.Range(0f, 1f));
    }

    void Update()
    {
        if (mover == null) return;
        if (!mover.IsRunning || mover.IsLocked) return;

        if (Input.GetKeyDown(lockKey))
        {
            mover.Lock();

            float y01 = mover.GetPointer01();
            QTEResult result = Evaluate(y01);

            OnResult?.Invoke(result, y01);
        }
    }

    QTEResult Evaluate(float y01)
    {
        if (zones != null)
        {
            for (int i = 0; i < zones.Length; i++)
            {
                var z = zones[i];
                if (y01 >= z.min && y01 <= z.max)
                    return z.result;
            }
        }
        return QTEResult.White;
    }
}
