using System.Collections;
using UnityEngine; 

public class QTEFlowController : MonoBehaviour
{
    [Header("Refs")]
    public QTEJudge judge;
    public QTEMover mover;
    public QTEAppleActor apple;
    public QTENewtonState newtonState;

    bool processing;   // 一轮处理中，禁止再次触发
    bool ended;        // 绿/红终局后锁死

    void OnEnable()
    {
        if (judge != null) judge.OnResult += OnQTEResult;
    }

    void OnDisable()
    {
        if (judge != null) judge.OnResult -= OnQTEResult;
    }

    void Start()
    {
        StartNextQTE();
    }

    void StartNextQTE()
    {
        if (ended || mover == null) return;
        mover.StartMove(UnityEngine.Random.Range(0f, 1f));
    }

    void OnQTEResult(QTEResult result, float y01)
    {
        if (ended || processing) return;
        processing = true;

        switch (result)
        {
            case QTEResult.White:
                StartCoroutine(Flow_White());
                break;

            case QTEResult.Green:
                StartCoroutine(Flow_Green());
                break;

            case QTEResult.Orange:
                StartCoroutine(Flow_Orange());
                break;

            case QTEResult.Red:
                StartCoroutine(Flow_Red());
                break;
        }
    }

    IEnumerator Flow_White()
    {
        if (apple != null)
            yield return apple.PlayShake();

        processing = false;
        StartNextQTE();
    }

    IEnumerator Flow_Orange()
    {
        if (apple != null)
            yield return apple.SpawnAndDropAndWaitLanded();

        if (newtonState != null)
            newtonState.SetState(2);

        processing = false;
        StartNextQTE();
    }

    IEnumerator Flow_Green()
    {
        if (apple != null)
            yield return apple.SpawnAndDropAndWaitLanded();

        if (newtonState != null)
            newtonState.SetState(1);

        ended = true;      // 胜利终局
        processing = false;

        Debug.Log("WIN");
        // TODO: 这里触发你的胜利UI/结算
    }

    IEnumerator Flow_Red()
    {
        if (apple != null)
            yield return apple.SpawnAndDropAndWaitLanded();

        if (newtonState != null)
            newtonState.SetState(3);

        ended = true;      // 失败终局
        processing = false;

        Debug.Log("LOSE");
        // TODO: 这里触发你的失败UI/结算
    }
}
