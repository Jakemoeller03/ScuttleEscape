using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f; 
    public float gravity = -9.81f; 
    public float jumpHeight = 2f;
    public float groundCheckDistance = 0.2f;
    public LayerMask groundMask;

    private Vector3 velocity;
    private CharacterController controller;
    private bool isGrounded;
    AnimationStateChanger animationStateChanger;
    public AudioSource footstepAudio;
    public float footstepVolume = 0.7f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        animationStateChanger = GetComponent<AnimationStateChanger>();
    }

    void Update()
    {
        Vector3 feetPosition = transform.position + Vector3.down * (controller.height / 2f - controller.skinWidth);

        isGrounded = Physics.CheckSphere(feetPosition, groundCheckDistance, groundMask);

        float moveZ = Input.GetAxis("Horizontal");
        float moveX = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(moveX, 0f, -moveZ);
        if (move.magnitude > 1f)
            move.Normalize();

        if (controller.enabled)
            controller.Move(move * moveSpeed * Time.deltaTime);

        if (move.magnitude > 0.1f)
        {
            animationStateChanger.ChangeAnimationState("Walking");
            Quaternion targetRotation = Quaternion.LookRotation(move);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 10f);

            if (isGrounded && !footstepAudio.isPlaying)
            {
                footstepAudio.volume = footstepVolume;
                footstepAudio.Play();
            }
        }
        else
        {
            animationStateChanger.ChangeAnimationState("Idle");

            if (footstepAudio.isPlaying)
                footstepAudio.Stop();
        }


        if (isGrounded)
        {
            if (Input.GetButtonDown("Jump"))
            {
                animationStateChanger.ChangeAnimationState("Jump");
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
        }
        if (!isGrounded && footstepAudio.isPlaying)
        {
            footstepAudio.Stop();
        }
        velocity.y += gravity * Time.deltaTime;

        if (controller.enabled)
            controller.Move(velocity * Time.deltaTime);
    }
}