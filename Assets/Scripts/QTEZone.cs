using UnityEngine;

public enum QTEResult { White, Green, Orange, Red }

[System.Serializable]
public struct QTEZone
{
    public QTEResult result;
    [Range(0f, 1f)] public float min;
    [Range(0f, 1f)] public float max;
    public Color color;
}
