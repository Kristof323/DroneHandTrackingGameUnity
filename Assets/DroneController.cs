using UnityEngine;

public class DroneController : MonoBehaviour
{
    [Header("WASD Movement Settings")]
    public float moveSpeed = 15f;
    public float verticalSpeed = 8f;
    public float rotateSpeed = 60f;
    public float landSpeed = 0.8f;

    [Header("Hand Movement Settings")]
    public float handMoveSpeed = 20f;
    public float handVerticalSpeed = 15f;

    [Header("Tilt Settings")]
    public float maxTiltAngle = 20f;
    public float tiltSpeed = 5f;

    [Header("Propellers")]
    public Transform[] propellers;
    public float propellerFlySpeed = 800f;
    private float currentPropSpeed = 0f;

    [Header("State")]
    public bool isFlying = false;
    public float groundY = 0f;

    [Header("Hand Sensitivity")]
    public float handZSensitivity = 8f;
    public float handRotateMultiplier = 2f;

    private float currentTiltX = 0f;
    private float currentTiltZ = 0f;
    private float inputX = 0f;
    private float inputZ = 0f;
    private bool isLanding = false;
    private CharacterController cc;

    void Start()
    {
        cc = GetComponent<CharacterController>();
    }

    void Update()
    {
        UpdatePropellers();
        HandleKeyboardInput();
        ApplyTilt();
    }

    void HandleKeyboardInput()
    {
        inputX = 0f;
        inputZ = 0f;
        float y = 0f;
        float rot = 0f;

        if (!isFlying && Input.GetKey(KeyCode.UpArrow))
        {
            isFlying = true;
            return;
        }

        if (!isFlying) return;

        if (Input.GetKey(KeyCode.W)) inputZ = 1f;
        if (Input.GetKey(KeyCode.S)) inputZ = -1f;
        if (Input.GetKey(KeyCode.A)) inputX = -1f;
        if (Input.GetKey(KeyCode.D)) inputX = 1f;
        if (Input.GetKey(KeyCode.UpArrow)) y = 1f;
        if (Input.GetKey(KeyCode.DownArrow)) y = -1f;
        if (Input.GetKey(KeyCode.LeftArrow)) rot = -1f;
        if (Input.GetKey(KeyCode.RightArrow)) rot = 1f;

        Vector3 move = transform.TransformDirection(new Vector3(inputX, y, inputZ));
        cc.Move(move * moveSpeed * Time.deltaTime);
        transform.Rotate(Vector3.up, rot * rotateSpeed * Time.deltaTime);
    }

    void ApplyTilt()
    {
        float targetTiltX = isFlying ? inputZ * maxTiltAngle : 0f;
        float targetTiltZ = isFlying ? -inputX * maxTiltAngle : 0f;

        currentTiltX = Mathf.Lerp(currentTiltX, targetTiltX, Time.deltaTime * tiltSpeed);
        currentTiltZ = Mathf.Lerp(currentTiltZ, targetTiltZ, Time.deltaTime * tiltSpeed);

        float currentYaw = transform.eulerAngles.y;
        transform.rotation = Quaternion.Euler(currentTiltX, currentYaw, currentTiltZ);
    }

    void UpdatePropellers()
    {
        float targetSpeed = isFlying ? propellerFlySpeed : 0f;
        currentPropSpeed = Mathf.Lerp(currentPropSpeed, targetSpeed, Time.deltaTime * 3f);

        if (propellers != null)
            foreach (Transform prop in propellers)
                if (prop != null)
                    prop.Rotate(Vector3.up, currentPropSpeed * Time.deltaTime);
    }

    public void TakeOff()
    {
        isFlying = true;
    }

    public void Land()
    {
        StartCoroutine(LandCoroutine());
    }

    private System.Collections.IEnumerator LandCoroutine()
    {
        isLanding = true;
        while (true)
        {
            RaycastHit hit;
            float minY;

            if (Physics.Raycast(transform.position, Vector3.down, out hit, 20f))
                minY = hit.point.y + 0.5f;
            else
                minY = groundY + 0.5f;

            if (transform.position.y <= minY + 0.05f)
            {
                isFlying = false;
                isLanding = false;
                currentPropSpeed = 0f;
                break;
            }

            cc.Move(-Vector3.up * landSpeed * Time.deltaTime);
            yield return null;
        }
    }

    public void MoveFromHand(float y, float z, float rotate)
    {
        if (!isFlying) return;
        inputZ = z;

        transform.Rotate(Vector3.up, rotate * rotateSpeed * handRotateMultiplier * Time.deltaTime);

        Vector3 forward = new Vector3(transform.forward.x, 0f, transform.forward.z).normalized;
        cc.Move(forward * z * handMoveSpeed * Time.deltaTime);
        cc.Move(Vector3.up * y * handVerticalSpeed * Time.deltaTime);
    }
}