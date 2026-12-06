using UnityEngine;

public class GameManagere : MonoBehaviour
{
    public static GameManagere instance;

    [Header("Settings")]
    public bool friendlyFire;

    private void Awake()
    {
        instance = this;
    }
}
