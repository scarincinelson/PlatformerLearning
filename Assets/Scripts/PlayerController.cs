using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private float _jumpForce;
    [SerializeField] private Transform _groundCheckTransform;
    [SerializeField] private bool _isGrounded;
    [SerializeField] private LayerMask _groundLayerMask;
    [SerializeField] private Animator _animator;

    private Rigidbody2D _rb;
    [SerializeField] private float _raycastDistance;
    [SerializeField] private SpriteRenderer _spriteRenderer;

    private bool _isMovingToRight;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>(); //Obtengo el componente RigidBody2D de mi objeto.
    }

    private void OnMove(InputValue inputValue) //inputValue es el valor de input de la acción llamada "Move". Ésto lo llama automaticamente el InputSystem.
    {
        Vector2 direction = inputValue.Get<Vector2>(); //Obtengo el Vector2 del input del jugador.
        _rb.linearVelocityX = direction.x * _speed; //Modifico la velocidad de mi RigidBody segun la dirección en X por la velocidad (_speed).

        if (direction.x > 0.01)
        {
            _isMovingToRight = true;
        }
        
        if(direction.x < -0.01)
        {
            _isMovingToRight = false;
        }

        //Animación
        _animator.SetFloat("XDirection", direction.x);

        _spriteRenderer.flipX = !_isMovingToRight;
    }

    private void OnJump()
    {
        if (_isGrounded)
        { 
            _rb.AddForceY(_jumpForce, ForceMode2D.Impulse);
        }
    }

    private void Update()
    {
        RaycastHit2D hit = Physics2D.Raycast(_groundCheckTransform.position, Vector2.down, _raycastDistance, _groundLayerMask.value);
        Debug.DrawRay(_groundCheckTransform.position, Vector2.down * _raycastDistance, Color.red);

        if (hit.collider == null)
        {
            _isGrounded = false;
        }
        else
        { 
            _isGrounded = true;
        }

        _animator.SetFloat("YVelocity", _rb.linearVelocityY);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Trigger detectado, del objeto: {collision.gameObject.name}");

        if (collision.gameObject.CompareTag("Finish"))
        {
            GameManager.Instance.CheckWinCondition();
        }
    }

}
