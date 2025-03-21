using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float speed = 10f;
    public float speedBoost = 2.5f;
    public float movementAcceleration = 15f;
    public float rotationSpeed = 100f;
    public float zoomSpeed = 15f;
    public float minHeight = 3f;
    public float maxHeight = 25f;

    public float minX = -100f;
    public float maxX = 100f;
    public float minZ = -100f;
    public float maxZ = 100f;
    public float basePitchAngle = 45f;
    public float heightToAngleRatio = 0.6f;

    private Vector3 targetPosition;
    private Quaternion targetRotation;
    private float targetHeight;
    private float currentHeight;
    private Vector3 currentVelocity = Vector3.zero;

    void Start()
    {
        targetPosition = transform.position;
        targetRotation = transform.rotation;
        targetHeight = transform.position.y;
        currentHeight = transform.position.y;
    }

    void Update()
    {
        HandleInput();
        UpdateCamera();
    }

    void HandleInput()
    {
        Vector3 moveDirection = Vector3.zero;

        if (Input.GetKey(KeyCode.W))
            moveDirection += transform.forward;
        if (Input.GetKey(KeyCode.S))
            moveDirection -= transform.forward;
        if (Input.GetKey(KeyCode.D))
            moveDirection += transform.right;
        if (Input.GetKey(KeyCode.A))
            moveDirection -= transform.right;

        moveDirection.y = 0;
        moveDirection.Normalize();

        float currentMoveSpeed = speed;
        if (Input.GetKey(KeyCode.LeftShift))
            currentMoveSpeed *= speedBoost;

        if (moveDirection.magnitude > 0.03f)
            targetPosition += moveDirection * currentMoveSpeed * Time.deltaTime;

        float scrollInput = Input.GetAxis("Mouse ScrollWheel");

        if (scrollInput != 0)
        {
            targetHeight = Mathf.Clamp(targetHeight - scrollInput * zoomSpeed, minHeight, maxHeight);
            UpdateCameraPitch();
        }
    }

    void UpdateCameraPitch()
    {
        float heightRatio = Mathf.InverseLerp(minHeight, maxHeight, targetHeight);
        float pitchAngle = Mathf.Lerp(basePitchAngle, 90f, heightRatio * heightToAngleRatio);

        Vector3 eulerAngles = targetRotation.eulerAngles;
        eulerAngles.x = pitchAngle;
        targetRotation = Quaternion.Euler(eulerAngles);
    }

    void UpdateCamera()
    {
        targetPosition.x = Mathf.Clamp(targetPosition.x, minX, maxX);
        targetPosition.z = Mathf.Clamp(targetPosition.z, minZ, maxZ);

        Vector3 newPosition = Vector3.SmoothDamp(transform.position, targetPosition, ref currentVelocity, 1f / movementAcceleration, Mathf.Infinity, Time.deltaTime);

        currentHeight = Mathf.Lerp(currentHeight, targetHeight, Time.deltaTime * zoomSpeed);
        newPosition.y = currentHeight;

        transform.position = newPosition;

        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed * 0.1f);
    }
}
