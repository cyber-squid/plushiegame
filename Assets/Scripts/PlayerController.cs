using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float maxSpeed = 4f;
    [SerializeField] float acceleration = 12f;
    [SerializeField] float deceleration = 15f;

    Rigidbody2D rb;
    public Vector2 input;
    Vector2 velocity;

    public bool lockVerticalMovement = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        if (lockVerticalMovement)
        {
            vertical = 0;
        }

        input = new Vector2(horizontal, vertical).normalized;
    }

    void FixedUpdate()
    {
        if (DialogueManager.Instance.IsDialogueActive)
        {
            rb.velocity = new Vector2(0, 0);
            return;
        }

        if (input != Vector2.zero)
        {
            velocity = Vector2.MoveTowards(
                velocity,
                input * maxSpeed,
                acceleration * Time.fixedDeltaTime
            );
        }
        else
        {
            velocity = Vector2.MoveTowards(
                velocity,
                Vector2.zero,
                deceleration * Time.fixedDeltaTime
            );
        }

        rb.velocity = velocity;
    }
}
