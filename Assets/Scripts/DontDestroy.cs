using UnityEngine;

public class DontDestroy : MonoBehaviour
{

    private static GameObject[] persistenceObjects = new GameObject[3];
    public int objectIndex;

    void Awake()
    {
        if (persistenceObjects[objectIndex] == null) // Don't have a player in scene so don't destroy the player
        {
            persistenceObjects[objectIndex] = gameObject;
            DontDestroyOnLoad(gameObject);
        }

        else if (persistenceObjects[objectIndex] != gameObject)
        {
            Destroy(gameObject);
        }
    }


}
