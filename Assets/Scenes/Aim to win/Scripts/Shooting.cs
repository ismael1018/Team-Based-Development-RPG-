using UnityEngine;

public class Shooting : MonoBehaviour
{
    public GameObject hitboxPrefab;
    public Transform center;
    public float hitboxLifetime = 1f;
    [SerializeField] private SideView_AimToWin_Script sideView;


    private void Start()
    {
        if(sideView == null)
        {
            sideView = SideView_AimToWin_Script.Instance;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            sideView.ShotPressed();

            if (hitboxPrefab == null || center == null)
            {
                Debug.LogWarning("Hitbox reminder");
                return;
            }

            GameObject hitbox = Instantiate(hitboxPrefab, center.position, Quaternion.identity);
            Destroy(hitbox, hitboxLifetime);
        }
    }
}