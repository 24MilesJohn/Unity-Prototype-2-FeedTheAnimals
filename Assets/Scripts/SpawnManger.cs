using Unity.Burst.Intrinsics;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpawnManger : MonoBehaviour
{
    public GameObject[] animalPrefabs;
    // public InputAction spawnAction;
    private float spawnRangeX = 15;
    private float spawnPosY = 20;
    public float startDeley = 2;
    public float spawnInterval = 1.5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("HorizonSpawnRandomAnimal", startDeley, spawnInterval);
        // spawnAction.Enable();
        InvokeRepeating("VerticalSpawnRandomAnimal", startDeley, spawnInterval);
    }

    // Update is called once per frame
    void Update()
    {

    }
    void HorizonSpawnRandomAnimal()
    {
        int animalIndex = Random.Range(0, animalPrefabs.Length);
        int leftOrRight = Random.Range(0, 2);
        Vector3 pawnPos;
        Quaternion pawnRotation;
        float HorizonSpawnPosX = 25;
        float hoorizonSpawnPosY = Random.Range(4, 13);
        if (leftOrRight == 0)
        {
            pawnPos = new Vector3(-HorizonSpawnPosX, 0, hoorizonSpawnPosY);
            pawnRotation = Quaternion.Euler(0, 90, 0);
        }
        else
        {
            pawnPos = new Vector3(HorizonSpawnPosX, 0, hoorizonSpawnPosY);
            pawnRotation = Quaternion.Euler(0, -90, 0);
        }
        Instantiate(animalPrefabs[animalIndex], pawnPos, pawnRotation);
    }
    void VerticalSpawnRandomAnimal()
    {
        int animalIndex = Random.Range(0, animalPrefabs.Length);
        Vector3 pawnpos = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), 0, spawnPosY);
        Instantiate(animalPrefabs[animalIndex], pawnpos, animalPrefabs[animalIndex].transform.rotation);
    }
}
