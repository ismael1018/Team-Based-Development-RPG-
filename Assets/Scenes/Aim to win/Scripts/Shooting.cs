using UnityEngine;

public class Shooting : MonoBehaviour
{
    public GameObject hitboxPrefab;
    public Transform center;
    public float hitboxLifetime = 1f;
    [SerializeField] private SideView_AimToWin_Script sideView;

    [Header("Sound Effects")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip shootSound;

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
            if (sideView != null)
            {
                sideView.ShotPressed();
            }

            if (hitboxPrefab == null || center == null)
            {
                Debug.LogWarning("Hitbox reminder");
                return;
            }

            if (audioSource != null && shootSound != null) 
            {
                audioSource.PlayOneShot(shootSound);
            }

            GameObject hitbox = Instantiate(hitboxPrefab, center.position, Quaternion.identity);
            Destroy(hitbox, hitboxLifetime);
        }
    }
}