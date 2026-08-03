using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _runModifier;
    private float _runMultiplier;
    private float _isRunning;
    private Vector2 _input;

    [Header("Disparo")]
    [SerializeField] private GameObject _bullet;
    [SerializeField] private float _shootCooldown;
    private float _shootTimer;
    private float _isShooting;

    private Rigidbody2D _rigidbody2D;
    private PlayerInput _playerInput;

    private void Awake()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _playerInput = GetComponent<PlayerInput>();
    }

    private void Update()
    {
        ReadInput();
        Debug.Log(_input);

        if (_isRunning == 1)
        {
            _runMultiplier = _runModifier;
        }
        else
        {
            _runMultiplier = 1;
        }

        // Lógica de disparo
        _shootTimer += Time.deltaTime;
        if (_shootTimer >= _shootCooldown)
        {
            Shoot();
            _shootTimer = 0;
        }
    }

    private void FixedUpdate()
    {
        _rigidbody2D.MovePosition(_rigidbody2D.position + _input * _moveSpeed * _runMultiplier * Time.fixedDeltaTime);
    }

    private void ReadInput()
    {
        _input = _playerInput.actions["Move"].ReadValue<Vector2>();
        _isRunning = _playerInput.actions["Run"].ReadValue<float>();
        _isShooting = _playerInput.actions["Shoot"].ReadValue<float>();
    }

    private void Shoot()
    {
        if (_isShooting != 0)
        {
            Instantiate(_bullet, transform.position, transform.rotation);
        }
    }
}
