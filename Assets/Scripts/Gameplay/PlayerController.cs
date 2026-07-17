using UnityEngine;

namespace SandboxMicroWorld.Gameplay
{
    /// <summary>
    /// 玩家角色控制器 - 第三人称移动和相机
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        public float moveSpeed = 5f;
        public float rotationSpeed = 10f;
        public CharacterController characterController;

        [Header("Camera")]
        public Camera mainCamera;
        public float mouseSensitivity = 2f;
        
        private Vector3 moveDirection = Vector3.zero;
        private float cameraRotationX = 0f;
        private float cameraRotationY = 0f;

        private void Start()
        {
            if (characterController == null)
                characterController = GetComponent<CharacterController>();
            
            if (mainCamera == null)
                mainCamera = Camera.main;

            Cursor.lockState = CursorLockMode.Locked;
        }

        private void Update()
        {
            HandleInput();
            HandleCameraRotation();
            ApplyMovement();
        }

        private void HandleInput()
        {
            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");

            Vector3 forward = mainCamera.transform.forward;
            Vector3 right = mainCamera.transform.right;

            forward.y = 0;
            right.y = 0;

            forward.Normalize();
            right.Normalize();

            moveDirection = (forward * vertical + right * horizontal).normalized * moveSpeed;

            // 旋转角色面向相机前方
            if (moveDirection.magnitude > 0.1f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }

        private void HandleCameraRotation()
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

            cameraRotationY += mouseX;
            cameraRotationX -= mouseY;
            cameraRotationX = Mathf.Clamp(cameraRotationX, -30f, 60f);

            mainCamera.transform.rotation = Quaternion.Euler(cameraRotationX, cameraRotationY, 0);
        }

        private void ApplyMovement()
        {
            if (characterController.isGrounded)
            {
                moveDirection.y = 0;
            }
            else
            {
                moveDirection.y -= 9.81f * Time.deltaTime;
            }

            characterController.Move(moveDirection * Time.deltaTime);
        }
    }
}
