using UnityEngine;
using TMPro;
using System.Collections;

public class ScoreUI : MonoBehaviour
{
    public TMP_Text scoreText;

    public void Show(float s)
    {
        scoreText.text = "Score: " + Mathf.RoundToInt(s);
    }
}
