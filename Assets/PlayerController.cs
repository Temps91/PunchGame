using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed;
    public float aumento;
    public float decremento;
    public float forceJump;
    private Rigidbody rb;
    public bool canChainJump;
    public bool onAir;
    public GameObject tpPrefab;
    public Transform shootPoint;


    public void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    [System.Obsolete]
    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        if (vertical > 0)
        {
            speed += aumento * Time.deltaTime;
        }
        else
        {
            speed -= decremento * Time.deltaTime;
            if (speed <= 5)
            {
                speed = 5;
            }
        }

        if (Input.GetKeyDown(KeyCode.Space) && onAir)
        {
            rb.AddForce(0f, forceJump, 0f, ForceMode.Impulse);
        }
        else if (Input.GetKeyDown(KeyCode.Space) && canChainJump)
        {
            rb.AddForce(0f, forceJump, 0f, ForceMode.Impulse);
            canChainJump = false;
        }
        else if (Input.GetKeyDown(KeyCode.Space) && !onAir && !canChainJump)
        {
            return;
        }

        if (Input.GetMouseButtonDown(1))
        {
            GameObject obj = Instantiate(tpPrefab,shootPoint.position, shootPoint.rotation);
        }

        Vector3 direction = transform.forward * vertical + transform.right * horizontal;

        Vector3 velocity = direction * speed;
        velocity.y = rb.velocity.y;

        rb.velocity = velocity;
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Floor"))
        {
            onAir = true;
            canChainJump = false;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Floor"))
        {
            onAir = false;
            canChainJump = true;
        }
    }





}
