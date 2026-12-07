using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public InputAction horizoninput;
    public Vector2 moveAction;
    public float speed;
    public float xRange;
    private float zRange = 15f;
    public GameObject projectile;
    public InputAction fireAction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        horizoninput.Enable();
        fireAction.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.position.x < -xRange)
        {
            transform.position = new Vector3(-xRange, transform.position.y, transform.position.z);
        }
        if (transform.position.x > xRange)
        {
            transform.position = new Vector3(xRange, transform.position.y, transform.position.z);
        }
        if (transform.position.z < 0)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, 0);
        }
        if (transform.position.z > zRange)
        {
            transform.position = new Vector3(transform.position.x, transform.position.y, zRange);
        }
        moveAction = horizoninput.ReadValue<Vector2>();

        transform.Translate(Vector3.right * Time.deltaTime * speed * moveAction.x);
        transform.Translate(Vector3.forward * Time.deltaTime * speed * moveAction.y);
        if (fireAction.triggered)
        {
            Instantiate(projectile, transform.position, projectile.transform.rotation);
        }
    }
}
