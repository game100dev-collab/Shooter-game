using Unity.Cinemachine;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public static CameraManager instance;

    private CinemachineCamera cinemachineCamera;
    private CinemachinePositionComposer cinemachinePosition;

    [Header("Camera Distance")]
    [SerializeField] private bool canChangeCameraDistance;
    [SerializeField] private float distanceChangeRate;
    private float targetCameraDistance;
    

    private void Awake()
    {
        if (instance == null) 
            instance = this;
        else
        {
            Debug.Log("You have more then one Camera Manager");
            Destroy(gameObject);
        } 


        cinemachineCamera = GetComponentInChildren<CinemachineCamera>();
        cinemachinePosition = cinemachineCamera.GetComponent<CinemachinePositionComposer>();
    }

    private void Update()
    {
        UpdateCameraDistance();
    }

    private void UpdateCameraDistance()
    {
        if (canChangeCameraDistance == false)
            return;

        float currentDistance = cinemachinePosition.CameraDistance;

        if (Mathf.Abs(targetCameraDistance - currentDistance) < 0.1f)
            return;
        

        cinemachinePosition.CameraDistance = 
            Mathf.Lerp(currentDistance, targetCameraDistance, distanceChangeRate * Time.deltaTime);
        
    }

    public void ChangeCameraDistance(float distance) => targetCameraDistance = distance;
}
