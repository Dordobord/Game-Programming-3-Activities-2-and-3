using Unity.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal.Internal;

public class PlayerMovement : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float jumpHeight = 3f;

    [Header("References")]
    [SerializeField] private CharacterController cc;
    private float gravity = -50f;
    private float ySpeed = 0f;
    private Vector3 moveDirection;

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        if (cc.isGrounded)
        {
            Vector3 move = transform.right * x + transform.forward * z;
            move.Normalize();

            moveDirection = move * moveSpeed;

            if (Input.GetButtonDown("Jump"))
            {
                ySpeed = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
        }

        ySpeed += gravity * Time.deltaTime;

        Vector3 finalMovement = moveDirection + Vector3.up * ySpeed;
        cc.Move(finalMovement * Time.deltaTime);

        if(cc.isGrounded && ySpeed < 0f)
        {
            ySpeed = -2f;
        }
    } 
}
