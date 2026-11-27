using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class LinearMover : MonoBehaviour
{
    private Rigidbody2D _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _rigidbody.gravityScale = 0;
    }

    public void Move(Vector2 direction, float speed)
    {
        _rigidbody.linearVelocity = direction * speed;
    }
}