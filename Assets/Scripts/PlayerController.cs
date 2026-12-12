using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    private Rigidbody2D rigid;
    public InputActionReference movement;


    public float speed = 10F;
    public Rigidbody2D camera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigid = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector2 displacement = movement.action.ReadValue<Vector2>().normalized;
        move(displacement);
    }

    void move(Vector2 displacement)
    {
        Vector2 newPosition = rigid.position + displacement * speed;
        rigid.linearVelocity  = displacement * speed;
        camera.position = rigid.position;
    }
}
