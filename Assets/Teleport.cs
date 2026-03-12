using UnityEngine;

public class Teleport : MonoBehaviour
{
    public Rigidbody rb;
    public Vector3 finalPos;
    public float forceTp;


    void Start()
    {
        rb = GetComponent<Rigidbody>();

        Debug.DrawRay(transform.position, transform.forward * 5, Color.red, 5f);

        rb.velocity = transform.forward * forceTp;
    }
}
