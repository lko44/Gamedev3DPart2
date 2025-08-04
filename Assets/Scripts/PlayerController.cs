using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    public float movementSpeed;
    public CharacterController CharacterController;
    public float rotationSpeed;

    public float jumpHeight = 2f;
    public float gravity = -9.81f;

    private Vector2 rotation;
    private Vector3 velocity;

    // Update is called once per frame
    void Update()
    {
        Movement();
        Rotation();
        ApplyGravityAndJump();
    }

    void Movement()
    {
        float moveX = Input.GetAxis("Horizontal");
        float moveZ = Input.GetAxis("Vertical");

        Vector3 move = transform.right * moveX + transform.forward * moveZ;

        //movement = transform.TransformDirection(movement);

        // Small downward push to keep grounded even when idle
        if (CharacterController.isGrounded && velocity.y < 0)
        {
            move.y = -2f;
        }

        CharacterController.Move(move * movementSpeed * Time.deltaTime);

    }

    void Rotation()
    {
        rotation.x += Input.GetAxis("Mouse X") * rotationSpeed;
        rotation.y += Input.GetAxis("Mouse Y") * rotationSpeed;

        //rotation.y = Mathf.Clamp(value: movement * movementSpeed * Time.deltaTime);

        transform.localRotation = Quaternion.Euler(x: rotation.y, y: rotation.x, z: 0);
    }

    void ApplyGravityAndJump()
    {
        if (CharacterController.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // Keeps character "stuck" to ground
        }

        if (Input.GetButtonDown("Jump") && CharacterController.isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;
        CharacterController.Move(velocity * Time.deltaTime);
    }

}
