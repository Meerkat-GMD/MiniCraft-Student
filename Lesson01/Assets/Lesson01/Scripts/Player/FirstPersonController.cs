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

        // TODO Day 1: WASD 입력을 플레이어 기준 이동 속도로 변환하세요.
        // Hint 1: Horizontal과 Vertical 축을 읽어 Vector3 입력을 만듭니다.
        // Hint 2: 대각선이 빨라지지 않도록 Vector3.ClampMagnitude를 사용합니다.
        // Hint 3: 입력 생성 → 크기 제한 → transform.TransformDirection → moveSpeed 곱하기 순서입니다.
        private Vector3 CalculatePlanarVelocity()
        {
            return Vector3.zero;
        }

        // TODO Day 1: 접지, 점프, 중력을 이용해 수직 속도를 계산하세요.
        // Hint 1: 접지 상태에서 내려가는 중이면 verticalVelocity를 작은 음수로 고정합니다.
        // Hint 2: Jump 입력이 들어오면 Mathf.Sqrt(jumpHeight * -2f * gravity)를 사용합니다.
        // Hint 3: 접지 보정 → 점프 검사 → gravity * Time.deltaTime 누적 → 속도 반환 순서입니다.
        private float CalculateVerticalVelocity()
        {
            return verticalVelocity;
        }

        // TODO Day 1: 마우스로 플레이어의 좌우 회전과 카메라 상하 회전을 구현하세요.
        // Hint 1: Mouse X는 플레이어 yaw, Mouse Y는 카메라 pitch에 사용합니다.
        // Hint 2: pitch를 -85도에서 85도 사이로 제한합니다.
        // Hint 3: 입력 읽기 → sensitivity 적용 → pitch 누적 및 제한 → 두 Transform 회전 순서입니다.
        private void HandleLook()
        {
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
