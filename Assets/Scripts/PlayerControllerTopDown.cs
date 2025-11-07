using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerTopDown : MonoBehaviour
{
    private Animator _animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnMove(InputValue inputValue)
    {
        var nomalizedDirection = inputValue.Get<Vector2>().normalized;

        _animator.SetFloat("DirectionMagnitude", nomalizedDirection.magnitude);

        if (nomalizedDirection == Vector2.zero) return;

        _animator.SetFloat("XDirection", nomalizedDirection.x);
        _animator.SetFloat("YDirection", nomalizedDirection.y);
    }
}
