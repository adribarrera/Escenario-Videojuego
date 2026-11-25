using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public float speed = 5f;        // tiles per second (1 tile = 16px = 1 unit)
    public float jumpSpeed = 12.4f; // about 2.6 tiles of height at gravityScale 3
    public float levelWidth = 40f;  // 640px / 16
    public float camY = 6f;         // level is 12 tiles tall, centred at y = 6

    Rigidbody2D rb;
    SpriteRenderer sr;
    Camera cam;
    float move;
    bool jump, grounded;

#if UNITY_6000_0_OR_NEWER
    Vector2 Vel { get => rb.linearVelocity; set => rb.linearVelocity = value; }
#else
    Vector2 Vel { get => rb.velocity; set => rb.velocity = value; }
#endif

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        cam = Camera.main;
        rb.gravityScale = 3f;
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.sharedMaterial = new PhysicsMaterial2D { friction = 0f }; // no sticking to walls
    }

    void Update()
    {
        move = Input.GetAxisRaw("Horizontal");
        if (Input.GetButtonDown("Jump")) jump = true;
        if (move != 0) sr.flipX = move < 0;
    }

    void FixedUpdate()
    {
        Vel = new Vector2(move * speed, Vel.y);
        if (jump && grounded) Vel = new Vector2(Vel.x, jumpSpeed);
        jump = false;
        grounded = false; // OnCollisionStay2D sets it again before the next step
    }

    void OnCollisionStay2D(Collision2D c)
    {
        foreach (var p in c.contacts)
            if (p.normal.y > 0.5f) grounded = true;
    }
}