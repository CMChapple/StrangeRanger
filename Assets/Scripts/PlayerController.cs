using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    private Rigidbody2D rigid;
    public InputActionReference movement;
    public Animator animation;


    public float speed = 10F;
    public Rigidbody2D camera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigid = GetComponent<Rigidbody2D>();
        animation = GetComponent<Animator>();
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

        if (displacement[1] < 0)
        {
            animation.SetBool("runNorth", false); animation.SetBool("runEast",  false);
            animation.SetBool("runSouth", true);  animation.SetBool("runWest",  false);

        } else if (displacement[1] > 0)
        {
            animation.SetBool("runNorth", true);  animation.SetBool("runEast",  false);
            animation.SetBool("runSouth", false); animation.SetBool("runWest",  false);
        }
        else if (displacement[1] > 0)
        {
            animation.SetBool("runNorth", false); animation.SetBool("runEast",  true);
            animation.SetBool("runSouth", false); animation.SetBool("runWest",  false);
        }
        else if (displacement[1] < 0)
        {
            animation.SetBool("runNorth", false); animation.SetBool("runEast", false);
            animation.SetBool("runSouth", false); animation.SetBool("runWest", true);
        }
        else
        {
            animation.SetBool("runNorth", false); animation.SetBool("runSouth", false);
            animation.SetBool("runEast",  false); animation.SetBool("runWest", false);
        }
    }
}
