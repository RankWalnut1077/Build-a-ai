using UnityEngine;

namespace BuildAAi.Player
{
    [RequireComponent(typeof(CharacterController))]
    public sealed class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 6f;
        [SerializeField] private float jumpHeight = 1.35f;
        [SerializeField] private float gravity = -22f;

        [Header("Look")]
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private float mouseSensitivity = 2.2f;
        [SerializeField] private float maxLookAngle = 82f;

        private CharacterController characterController;
        private float verticalVelocity;
        private float pitch;
        private bool cursorCaptured = true;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
            if (cameraPivot == null && Camera.main != null)
                cameraPivot = Camera.main.transform;
        }

        private void Start()
        {
            SetCursorCaptured(true);
        }

        private void Update()
        {
            HandleCursor();
            if (cursorCaptured)
                HandleLook();

            HandleMovement();
        }

        private void HandleCursor()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                SetCursorCaptured(false);
            else if (Input.GetMouseButtonDown(0) && !cursorCaptured)
                SetCursorCaptured(true);
        }

        private void HandleLook()
        {
            if (cameraPivot == null) return;

            float yaw = Input.GetAxisRaw("Mouse X") * mouseSensitivity;
            float lookY = Input.GetAxisRaw("Mouse Y") * mouseSensitivity;

            pitch = Mathf.Clamp(pitch - lookY, -maxLookAngle, maxLookAngle);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            transform.Rotate(Vector3.up * yaw);
        }

        private void HandleMovement()
        {
            Vector3 input = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
            input = Vector3.ClampMagnitude(input, 1f);
            Vector3 horizontal = transform.TransformDirection(input) * moveSpeed;

            if (characterController.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;

            if (characterController.isGrounded && Input.GetKeyDown(KeyCode.Space))
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

            verticalVelocity += gravity * Time.deltaTime;
            Vector3 velocity = horizontal + Vector3.up * verticalVelocity;
            characterController.Move(velocity * Time.deltaTime);
        }

        public void ConfigureCameraPivot(Transform pivot)
        {
            cameraPivot = pivot;
        }

        public void SetCursorCaptured(bool captured)
        {
            cursorCaptured = captured;
            Cursor.lockState = captured ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !captured;
        }
    }
}
