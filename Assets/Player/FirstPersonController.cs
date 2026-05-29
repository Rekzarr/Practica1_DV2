using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonController : MonoBehaviour
{
    public float speed = 5.0f;
    public float sensitivity = 2.0f;
    public float gravity = -9.81f;

    public float walkingSpeed = 7.5f;
    public float lookSpeed = 2.0f;
    public float lookXLimit = 45.0f;

    CharacterController characterController;
    Vector3 moveDirection = Vector3.zero;
    private Transform cameraTransform;

    float rotationX = 0;

    private Vector2 moveInput; // WASD
    private Vector3 velocity;

    public InputActionReference move;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        cameraTransform = GetComponentInChildren<Camera>().transform;
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Movimiento del jugador
        float mouseX = Input.GetAxis("Mouse X") * sensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity;

        transform.Rotate(Vector3.up * mouseX);
        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -90f, 90f);
        cameraTransform.localRotation = Quaternion.Euler(rotationX, 0, 0);

        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;
        characterController.Move(move * speed * Time.deltaTime);

        if (characterController.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        velocity.y += gravity * Time.deltaTime;
        characterController.Move(velocity * Time.deltaTime);

        // Vector3 forward = transform.TransformDirection(Vector3.forward);
        // Vector3 right = transform.TransformDirection(Vector3.right);

        // float curSpeedX = walkingSpeed * Input.GetAxis("Vertical");
        // float curSpeedY = walkingSpeed * Input.GetAxis("Horizontal");
        // float movementDirectionY = moveDirection.y;

        // moveDirection = (forward * curSpeedX) + (right * curSpeedY);

        // // Aplicar gravedad
        // if (!characterController.isGrounded)
        // {
        //     moveDirection.y = movementDirectionY - (9.81f * Time.deltaTime);
        // }

        // characterController.Move(moveDirection * Time.deltaTime);

        // // Rotación de la cámara (Mirar alrededor)
        // rotationX += -Input.GetAxis("Mouse Y") * lookSpeed;
        // rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);

        // Camera.main.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
        // transform.rotation *= Quaternion.Euler(0, Input.GetAxis("Mouse X") * lookSpeed, 0);
    }
    
    public void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>(); // Captura el valor del Vector2 de WASD
        // Debug.Log(moveInput);
    }

}
