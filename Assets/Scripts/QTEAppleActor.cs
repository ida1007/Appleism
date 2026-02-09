using System.Collections;
using UnityEngine;

public class QTEAppleActor : MonoBehaviour
{
    [Header("Shake Apple")]
    public Animator treeAppleAnimator;       
    public string shakeTrigger = "Shake";
    public float shakeDuration = 0.6f;       

    [Header("Falling Apple")]
    public GameObject fallingApplePrefab;    
    public Transform dropSpawnPoint;       

    public IEnumerator PlayShake()
    {
        if (treeAppleAnimator != null && !string.IsNullOrEmpty(shakeTrigger))
            treeAppleAnimator.SetTrigger(shakeTrigger);

        yield return new WaitForSeconds(shakeDuration);
    }

    public IEnumerator SpawnAndDropAndWaitLanded()
    {
        if (fallingApplePrefab == null || dropSpawnPoint == null)
            yield break;

        GameObject obj = Instantiate(fallingApplePrefab, dropSpawnPoint.position, Quaternion.identity);

        var fa = obj.GetComponent<FallingApple>();
        if (fa == null)
        {
            Debug.LogWarning("[AppleActor] fallingApplePrefab missing FallingApple component.");
            yield break;
        }

        // µÈÂäµØ
        while (!fa.Landed)
            yield return null;
    }
}
