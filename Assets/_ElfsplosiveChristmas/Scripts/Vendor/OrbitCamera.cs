using UnityEngine;

public class OrbitCamera : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target; // The point or object to orbit around

    [Header("Orbit Settings")]
    [SerializeField] private float distance = 5f;
    [SerializeField] private float minDistance = 2f;
    [SerializeField] private float maxDistance = 10f;
    [SerializeField] private float orbitSpeed = 150f;
    [SerializeField] private float zoomSpeed = 2f;
    [SerializeField] private Vector2 pitchLimits = new Vector2(-20f, 80f);

    private float yaw;
    private float pitch;
    private Vector2 lastTouchPos;
    private bool isTouching;

    void Start()
    {
        if (target == null)
        {
            Debug.LogWarning("OrbitCamera: No target assigned — creating a dummy target at origin.");
            GameObject dummy = new GameObject("CameraTarget");
            target = dummy.transform;
        }

        // Initialize angles
        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;
    }

    void LateUpdate()
    {
        HandleInput();
        UpdateCameraPosition();
    }

    void HandleInput()
    {
        // --- Mouse input (desktop) ---
        if (Input.GetMouseButton(0))
        {
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");
            yaw += mouseX * orbitSpeed * Time.deltaTime;
            pitch -= mouseY * orbitSpeed * Time.deltaTime;
        }

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.001f)
        {
            distance -= scroll * zoomSpeed;
        }

        // --- Touch input (mobile) ---
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                lastTouchPos = touch.position;
                isTouching = true;
            }
            else if (touch.phase == TouchPhase.Moved && isTouching)
            {
                Vector2 delta = touch.deltaPosition;
                yaw += delta.x * orbitSpeed * 0.02f * Time.deltaTime;
                pitch -= delta.y * orbitSpeed * 0.02f * Time.deltaTime;
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                isTouching = false;
            }
        }
        else if (Input.touchCount == 2)
        {
            // Pinch to zoom
            Touch t0 = Input.GetTouch(0);
            Touch t1 = Input.GetTouch(1);

            float prevDist = (t0.position - t0.deltaPosition - (t1.position - t1.deltaPosition)).magnitude;
            float currentDist = (t0.position - t1.position).magnitude;
            float delta = currentDist - prevDist;

            distance -= delta * 0.01f * zoomSpeed;
        }

        pitch = Mathf.Clamp(pitch, pitchLimits.x, pitchLimits.y);
        distance = Mathf.Clamp(distance, minDistance, maxDistance);
    }

    void UpdateCameraPosition()
    {
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 offset = rotation * new Vector3(0, 0, -distance);
        transform.position = target.position + offset;
        transform.rotation = rotation;
    }
}
