using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Mover : MonoBehaviour
{
    [SerializeField] private float _tapForce;
    [SerializeField] private float _speed;
    [SerializeField] private float _rotationSpeed;
    [SerializeField] private float _minRotationZ;
    [SerializeField] private float _maxRotationZ;

    private Vector3 _startPosition;
    private Rigidbody2D _rigidbody;
    private float _currentAngle;

    private void Start()
    {
        _rigidbody = GetComponent<Rigidbody2D>();

        _startPosition = transform.position;
    }

    private void Update()
    {
        _currentAngle= Mathf.Lerp(_currentAngle, _minRotationZ, _rotationSpeed * Time.deltaTime);
            
        transform.rotation = Quaternion.Euler(0f,0f,_currentAngle);
    }

    public void Jump()
    {
        _rigidbody.linearVelocity = new Vector2(_speed, _tapForce);

      
        if (_currentAngle < _maxRotationZ)
            _currentAngle = _maxRotationZ;
    }

    public void Reset()
    {
        transform.position = _startPosition;
        transform.rotation = Quaternion .identity;
        _rigidbody.linearVelocity = Vector2.zero;
    }
}