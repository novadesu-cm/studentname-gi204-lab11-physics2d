using UnityEngine;
using UnityEngine.InputSystem;

public class Player2DController : MonoBehaviour
{
    public float speed = 5.0f;
    private Rigidbody2D _rb;
    private float _moveInputValue; // A=(-1), D=1

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Keyboard.current != null)
        {
            _moveInputValue = (Keyboard.current.dKey.isPressed ? 1 : 0)
                              - (Keyboard.current.aKey.isPressed ? 1 : 0);
        }

        _rb.linearVelocity = new Vector2(_moveInputValue * speed, _rb.linearVelocity.y);
    }
}