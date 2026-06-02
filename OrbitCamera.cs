using UnityEngine;

public class OrbitCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 2f;
    public float minDistance = 0.4f;
    public float maxDistance = 50f;
    
    public float panSpeed = 0.5f;
    public float rotateSpeed = 5f;
    public float zoomSpeed = 2f;
    
    public float minVerticalAngle = -80f;
    public float maxVerticalAngle = 80f;
    
    private Vector3 targetPosition;
    private float currentX = 0f;
    private float currentY = 20f;
    
    void Start()
    {
        if (target == null)
        {
            GameObject avatar = GameObject.Find("AnnaAvatar");
            if (avatar == null)
                avatar = FindObjectOfType<AnnaSimpleController>()?.gameObject;
            
            if (avatar != null)
            {
                target = avatar.transform;
                Debug.Log($"[OrbitCamera] Auto-found target: {avatar.name}");
            }
            else
            {
                Debug.LogWarning("[OrbitCamera] No target found - create empty GameObject as target");
                GameObject newTarget = new GameObject("CameraTarget");
                newTarget.transform.position = Vector3.zero;
                target = newTarget.transform;
            }
        }
        
        targetPosition = target.position;
        Vector3 angles = transform.eulerAngles;
        currentX = angles.y;
        currentY = angles.x;
        
        Debug.Log($"[OrbitCamera] Initialized - minDistance: {minDistance}, maxDistance: {maxDistance}, rotateSpeed: {rotateSpeed}");
        
        UpdateCameraPosition();
    }
    
    void LateUpdate()
    {
        if (target == null) return;
        
        bool rightClick = Input.GetMouseButton(1);
        bool middleClick = Input.GetMouseButton(2);
        bool leftClick = Input.GetMouseButton(0);
        
        if (rightClick)
        {
            float deltaX = Input.GetAxis("Mouse X") * rotateSpeed;
            float deltaY = -Input.GetAxis("Mouse Y") * rotateSpeed;
            
            currentX += deltaX;
            currentY += deltaY;
            currentY = Mathf.Clamp(currentY, minVerticalAngle, maxVerticalAngle);
        }
        else if (middleClick || leftClick)
        {
            float deltaX = -Input.GetAxis("Mouse X") * panSpeed * distance * 0.01f;
            float deltaY = -Input.GetAxis("Mouse Y") * panSpeed * distance * 0.01f;
            
            Vector3 right = transform.right;
            Vector3 up = transform.up;
            
            targetPosition += right * deltaX + up * deltaY;
        }
        
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0f)
        {
            float oldDistance = distance;
            distance -= scroll * zoomSpeed;
            distance = Mathf.Clamp(distance, minDistance, maxDistance);
            
            if (Mathf.Abs(oldDistance - distance) > 0.001f)
            {
                Debug.Log($"[OrbitCamera] Zoom: {distance:F3} (min: {minDistance}, max: {maxDistance})");
            }
        }
        
        if (Input.GetKeyDown(KeyCode.F))
        {
            targetPosition = target.position;
            Debug.Log("[OrbitCamera] Focused on target");
        }
        
        UpdateCameraPosition();
    }
    
    void UpdateCameraPosition()
    {
        Quaternion rotation = Quaternion.Euler(currentY, currentX, 0);
        Vector3 direction = rotation * Vector3.back;
        
        transform.position = targetPosition + direction * distance;
        transform.LookAt(targetPosition);
    }
}