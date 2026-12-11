using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    Rigidbody2D rigid;
    InputAction moveAction;
    public float speed = 0.5F;
    float[] bounds = { 10, 4 };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        rigid = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector2 movement = moveAction.ReadValue<Vector2>();
        Vector2 newPosition = rigid.position + movement * speed;

        if (newPosition.x > bounds[0] * -1 && newPosition.x < bounds[0] &&
            newPosition.y > bounds[1] * -1 && newPosition.y < bounds[1])
        {
            rigid.position = newPosition;
        }
    }
}
