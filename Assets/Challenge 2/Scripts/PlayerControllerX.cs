using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerX : MonoBehaviour
{
    public GameObject dogPrefab;
    public float SpawnCooldown = 1.0f;
    public float timer = 0;
    public InputAction fireAction;

    // Start is called before the first frame update
    void Start()
    {
        fireAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        //每一帧结束就减去对应时间，知道timer <=0 才算cd好 
        timer -= Time.deltaTime;
        // On spacebar press, send dog
        if (fireAction.triggered && timer <= 0)
        {
            Instantiate(dogPrefab, transform.position, dogPrefab.transform.rotation);
            //执行一次，冷却一次
            timer = SpawnCooldown;
        }
    }
}
