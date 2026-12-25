using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    private Rigidbody _rb;
    private Vector2 _dir;
    public Animator AnimatorObject;

    public float MoveSpeed = 10f;
    public float JumpForce = 6f;
    private bool _isGrounded = false;

    public float damping = 5f; 
    public float fallMultiplier = 2.5f; 
    public Transform GroundCheck;
    public LayerMask GroundLayer;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _dir = Vector2.zero;

        _rb.constraints = RigidbodyConstraints.FreezeRotation;
        _rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
    }

    void Update()
    {
        AnimatorObject.SetBool("IsRunning", _dir.magnitude > 0.1f);
        AnimatorObject.SetBool("IsJumping", !_isGrounded);

        CheckGrounded();
        RotateTowardMovement();
    }

    private void RotateTowardMovement()
    {
        Vector3 lookDirection = new Vector3(_dir.x, 0, _dir.y);
        if (lookDirection.magnitude > 0.1f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(lookDirection), Time.deltaTime * 10f);
        }
    }

    private void FixedUpdate()
    {
        Vector3 targetVelocity = new Vector3(_dir.x, 0, _dir.y) * MoveSpeed;
        Vector3 currentVelocity = _rb.velocity;

       
        Vector3 velocity = Vector3.Lerp(new Vector3(currentVelocity.x, 0, currentVelocity.z), targetVelocity, Time.fixedDeltaTime * damping);

        _rb.velocity = new Vector3(velocity.x, currentVelocity.y, velocity.z);

        ApplyExtraGravity();
    }

    public void OnMove(InputValue value)
    {
        _dir = value.Get<Vector2>().normalized;
    }

    public void OnJump(InputValue value)
    {
        if (_isGrounded && _rb.velocity.y < 1f)
        {
            _rb.velocity = new Vector3(_rb.velocity.x, 0f, _rb.velocity.z); 
            _rb.AddForce(Vector3.up * JumpForce, ForceMode.Impulse);
        }
    }

    private void CheckGrounded()
    {
        _isGrounded = Physics.CheckSphere(GroundCheck.position, 0.2f, GroundLayer);
    }

    private void ApplyExtraGravity()
    {
       
        if (!_isGrounded && _rb.velocity.y < 0)
        {
            _rb.velocity += Vector3.up * Physics.gravity.y * (fallMultiplier - 1f) * Time.fixedDeltaTime;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (GroundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(GroundCheck.position, 0.2f);
        }
    }
}
