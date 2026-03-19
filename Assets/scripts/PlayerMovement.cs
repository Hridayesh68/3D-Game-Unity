using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody rb;
[SerializeField] Transform groundCheck;
[SerializeField] float movementSpeed=5f;
[SerializeField] float jumpforce=5f;
[SerializeField]  LayerMask ground;
[SerializeField] AudioSource jumpSound;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        float horizontalinput = Input.GetAxis("Horizontal");
        float verticalinput = Input.GetAxis("Vertical");

        rb.linearVelocity = new Vector3(horizontalinput * movementSpeed, rb.linearVelocity.y, verticalinput *movementSpeed);

        if (Input.GetButtonDown("Jump") && IsGrounded())
        {
            jump();
      }
    }
    void jump()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpforce, rb.linearVelocity.z);
        jumpSound.Play();
    }
    private void OnCollisionEnter(Collision other) {
        if (other.gameObject.CompareTag("Enemy Head"))
        {
            Destroy(other.transform.parent.gameObject);
            jump();
        }
    }
    bool IsGrounded()
    {
       return Physics.CheckSphere(groundCheck.position, 0.3f,ground);
    }
}