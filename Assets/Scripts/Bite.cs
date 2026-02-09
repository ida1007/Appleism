using UnityEngine;

public class Bite : MonoBehaviour
{
    public GameObject biteMaskPrefab;
    public Transform mouth;
    public BiteEvaluate evaluator;
    public Transform biteParent; // 在Inspector拖一个BiteParent进来（可选）

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            // 1) 生成咬痕
            GameObject biteObj = Instantiate(biteMaskPrefab, mouth.position, Quaternion.identity);

            // 2) 同步大小（等比缩放）
            biteObj.transform.localScale = mouth.localScale;

            // 3) 设父物体（可选）
            if (biteParent != null)
                biteObj.transform.SetParent(biteParent, worldPositionStays: true);

            // 4) 立刻重新评分并显示
            if (evaluator != null)
            {
                evaluator.EvaluateAndShow(biteObj.transform);
            }
            else
            {
                Debug.LogWarning("[Bite] evaluator is not assigned.");
            }
        }
    }
}
