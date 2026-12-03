using UnityEngine;

public class Goblin_MoveScript : MonoBehaviour
{

    KeyCode leftKey = KeyCode.A;
    KeyCode rightKey = KeyCode.D;
    Vector2 direction;
    float speed = 10f;

    Rigidbody2D myRB;

    void Awake()
    {
        if(myRB == null)
        {
            myRB = GetComponent<Rigidbody2D>();
        }
    }
    void Start()
    {
        
    }

    void Update()
    {
        if(Input.GetKey(leftKey))
        {
            direction = new Vector2 (-1,0);
        }

        if(Input.GetKey(rightKey))
        {
            direction = new Vector2 (1,0);

        }

        if(Input.GetKeyUp(""))
        {

        }

        //hold left or right -> move there, let go -> go back to middle position

    }


    void FixedUpdate()
    {
        Move();
    }

    void Move()
    {
        myRB.linearVelocity = direction * speed;
    }
}
