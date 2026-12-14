using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class Weightspawner : MonoBehaviour
{
    public GameObject weightPrefab;
    public Transform leftSpawnPoint;
    public Transform rightSpawnPoint;
    public TMP_Text choiceText;
    public float choiceTime = 1f;
    public float spawnInterval = 1.5f;
    private float choiceTimer;
    private float spawnTimer;
    private bool choosingSide = false;
    private bool spawning = true;
    [SerializeField] private GameObject gm;
    public List<Transform> SpawnLocations;


    void Start()
    {
        spawnTimer = spawnInterval;

        if (choiceText != null)
        {
            choiceText.text = "";
        }
    }

    void Update()
    {
        if (!spawning || weightPrefab == null || leftSpawnPoint == null || rightSpawnPoint == null)
        {
            return;
        }

        if (!choosingSide)
        {
            spawnTimer -= Time.deltaTime;

            if (spawnTimer <= 0f)
            {
                choosingSide = true;
                choiceTimer = choiceTime;

                if (choiceText != null)
                {
                    choiceText.text = "Choose a side! Q: Left | E: Right";
                }
            }

            return;
        }

        choiceTimer -= Time.deltaTime;


        if (choiceTimer <= 0f)
        {
            int randomPoint = Random.Range(0, SpawnLocations.Count);

            SpawnWeight(SpawnLocations[randomPoint]);
        }
    }

    void SpawnWeight(Transform spawnPoint)
    {
        GameObject newobject = Instantiate(weightPrefab, spawnPoint.position, Quaternion.identity);
        newobject.GetComponent<Weights>().SetGM(gm);

        choosingSide = false;
        spawnTimer = spawnInterval;

        if (choiceText != null)
        {
            choiceText.text = "";
        }
    }
}
