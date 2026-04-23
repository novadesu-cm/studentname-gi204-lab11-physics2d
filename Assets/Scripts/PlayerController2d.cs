using UnityEngine;
using UnityEngine.InputSystem;

public class Player2DController : MonoBehaviour
{
    public float speed = 5.0f;
    private Rigidbody2D _rb;
    private float _moveInputValue;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Keyboard.current != null)
        {
            _moveInputValue = 0;

            if (Keyboard.current.aKey.isPressed)
                _moveInputValue = -1;

            if (Keyboard.current.dKey.isPressed)
                _moveInputValue = 1;
        }
    }

    void FixedUpdate()
    {
        _rb.linearVelocity = new Vector2(_moveInputValue * speed, _rb.linearVelocity.y);
    }
}