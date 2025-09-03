using FPS.Audio;
using FPS.Movement;
using System.Collections;
using UnityEngine;

public class Mover : MonoBehaviour
{
    private CharacterController controller;
    private Sprint sprint;
    private AudioManager audioManager;
    private GameManager gameManager;

    private float gravityValue = -9.81f;
    private float mouseX = 0f;
    private float mouseY = 0f;
    private float horizontalMove;
    private float verticalMove;

    private bool isGrounded;
    private bool canMove = true;
    public bool CanMove { get { return canMove; } set { canMove = value; } }
    private bool isWalking;
    private bool canLook = true;
    public bool CanLook { get { return canLook; } set { canLook = value; } }

    private Vector3 playerVelocity;
    private Vector3 move;

    private Quaternion targetCharacterRotation;
    private Quaternion targetCameraRotation;

    [Header("Player Movement Settings")]
    [SerializeField][Range(1, 10)] private float walkSpeed = 2f;
    [SerializeField][Range(1, 15)] private float mouseSensitivity = 3f;
    [SerializeField] private float cameraSmoothTime = 1f;
    [SerializeField] private float clampValue;

    void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();
        controller = GetComponent<CharacterController>();
        audioManager = GameObject.FindAnyObjectByType<AudioManager>();
        sprint = GetComponent<Sprint>();
        Cursor.lockState = CursorLockMode.Locked;
        mouseX = transform.eulerAngles.y;
        mouseY = Camera.main.transform.eulerAngles.x;
        StartCoroutine(StartLook());
    }

    void Update()
    {
        if (gameManager.IsGameOver()) return;
        if (gameManager.IsGamePaused()) return;
        isGrounded = controller.isGrounded;
        SetVelocity();
        isWalking = move.magnitude > 0;
        if (canMove)
        {
            Move();

        }
        else
        {
            isWalking = false;
            controller.Move(playerVelocity * Time.deltaTime);
        }
        HeadBobbingAnimation();
        PlayFootSteps();

    }

    private void LateUpdate()
    {
        if (gameManager.IsGamePaused()) return;
        if (canMove && canLook)
            Look();
    }

    private void SetVelocity()
    {
        if (isGrounded && playerVelocity.y < 0)
        {
            playerVelocity.y = 0;
        }
        playerVelocity.y += gravityValue * Time.deltaTime;
    }

    private void Move()
    {
        horizontalMove = Input.GetAxis("Horizontal");
        verticalMove = Input.GetAxis("Vertical");

        float moveSpeed = sprint.Run() ? sprint.SprintSpeed : walkSpeed;

        Vector3 forward = Camera.main.transform.forward;
        Vector3 right = Camera.main.transform.right;

        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        move = (forward * verticalMove + right * horizontalMove) * moveSpeed;

        controller.Move(move * Time.deltaTime);
        controller.Move(playerVelocity * Time.deltaTime);

    }

    private void Look()
    {
        mouseX += Input.GetAxis("Mouse X") * mouseSensitivity;
        mouseY -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        mouseY = Mathf.Clamp(mouseY, -clampValue, clampValue);

        targetCharacterRotation = Quaternion.Euler(0f, mouseX, 0f);
        targetCameraRotation = Quaternion.Euler(mouseY, 0f, 0f);

        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetCharacterRotation, cameraSmoothTime);
        Camera.main.transform.localRotation = Quaternion.Slerp(Camera.main.transform.localRotation, targetCameraRotation, cameraSmoothTime);

    }

    private void HeadBobbingAnimation()
    {
        Camera.main.transform.GetComponent<Animator>().SetBool("isWalking", isWalking);
    }

    private void PlayFootSteps()
    {
        audioManager.PlayFootstep(isWalking);
    }

    IEnumerator StartLook()
    {
        canLook = false;
        yield return new WaitForSeconds(1.5f);
        canLook = true;
    }
}
