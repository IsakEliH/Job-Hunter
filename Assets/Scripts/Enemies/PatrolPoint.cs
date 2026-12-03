using UnityEngine;

public class PatrolPoint : MonoBehaviour
{
    [Tooltip("Waiting time in seconds")]
    [Min(0f)]
    public float waitTime = 2f;
}
