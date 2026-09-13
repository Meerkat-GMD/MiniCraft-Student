using UnityEngine;

namespace MiniCraft
{
    [DisallowMultipleComponent]
    [RequireComponent(typeof(CharacterController))]
    public sealed class FirstPersonController : MonoBehaviour
    {
        [SerializeField] private CharacterController characterController;
        [SerializeField] private Transform cameraPivot;
        [SerializeField, Min(0f)] private float moveSpeed = 5f;
        [SerializeField, Min(0f)] private float lookSensitivity = 2f;
        [SerializeField, Min(0f)] private float jumpHeight = 1.2f;
        [SerializeField] private float gravity = -20f;

        private float pitch;
        private float verticalVelocity;
        private bool lookEnabled = true;

        private void Awake()
        {
            if (characterController == null)
            {
                characterController = GetComponent<CharacterController>();
            }
        }

        private void Start()
        {
            LockCursor();
        }

        private void Update()
        {
            UpdateCursorState();

            if (lookEnabled && Cursor.lockState == CursorLockMode.Locked)
            {
                HandleLook();
            }

            var velocity = CalculatePlanarVelocity();
            velocity.y = CalculateVerticalVelocity();
            characterController.Move(velocity * Time.deltaTime);
        }

        public void SetLookEnabled(bool enabled)
        {
            lookEnabled = enabled;
            if (!enabled)
            {
                UnlockCursor();
            }
        }

        private Vector3 CalculatePlanarVelocity()
        {
            var input = new Vector3(
                Input.GetAxisRaw("Horizontal"),
                0f,
                Input.GetAxisRaw("Vertical"));
            input = Vector3.ClampMagnitude(input, 1f);
            return transform.TransformDirection(input) * moveSpeed;
        }

        private float CalculateVerticalVelocity()
        {
            if (characterController.isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }

            if (characterController.isGrounded && Input.GetButtonDown("Jump"))
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }

            verticalVelocity += gravity * Time.deltaTime;
            return verticalVelocity;
        }

        private void HandleLook()
        {
            var yaw = Input.GetAxis("Mouse X") * lookSensitivity;
            var pitchDelta = Input.GetAxis("Mouse Y") * lookSensitivity;

            pitch = Mathf.Clamp(pitch - pitchDelta, -85f, 85f);
            cameraPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            transform.Rotate(Vector3.up * yaw);
        }

        private static void LockCursor()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        private static void UnlockCursor()
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private static void UpdateCursorState()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                UnlockCursor();
            }
            else if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
            {
                LockCursor();
            }
        }
    }
}
