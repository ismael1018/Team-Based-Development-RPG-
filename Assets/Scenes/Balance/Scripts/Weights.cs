using UnityEngine;

public class Weights : MonoBehaviour
{
    public float weightAmount = 1f;
    private Rigidbody2D weightBody;
    public GameObject gm;

    void Awake()
    {
        weightBody = GetComponent<Rigidbody2D>();

        if (weightBody != null)
        {
            weightBody.mass = weightAmount;
        }
    }

    public void SetGM(GameObject i)
    {
        gm = i;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Colldier: " + collision.gameObject.name);

        if (collision.transform.gameObject.CompareTag("Player"))
        {
            gm.GetComponent<GameManager>().EndGame(false);
        }
    }


}