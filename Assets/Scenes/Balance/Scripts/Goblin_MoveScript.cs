using UnityEngine;

public class Goblin_MoveScript : MonoBehaviour
{

    KeyCode leftKey = KeyCode.A;
    KeyCode rightKey = KeyCode.D;
    float speed = 10f;

    [SerializeField] private GameObject gm;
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


    }


    void FixedUpdate()
    {
        Move();
    }

    void Move()
    {
       float horizontal = Input.GetAxis("Horizontal");

        Vector2 direction = new Vector2(horizontal, 0f);
        transform.Translate(direction * speed * Time.deltaTime);
    }



}
