using UnityEngine;

public class Grapple : MonoBehaviour
{
    public Rigidbody rb;
    public Transform cameraTransform;
    public float maxDistance = 50f;
    public float grappleSpeed = 20f;

    private Vector3 grapplePoint;
    private bool isGrappling = false;

    public LayerMask grappleLayer;

    public void Start()
    {
            rb = GetComponent<Rigidbody>();
    }
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            ShootGrapple();
        }

        if (Input.GetMouseButtonUp(0))
        {
            StopGrapple();
        }

        if (isGrappling)
        {
            MoveToPoint();
        }
    }

    void ShootGrapple()
    {
        RaycastHit hit;

        if (Physics.Raycast(cameraTransform.position, cameraTransform.forward, out hit, maxDistance, grappleLayer))
        {

            grapplePoint = hit.point;
            isGrappling = true;
        }
    }

    void MoveToPoint()
    {
        Vector3 direction = (grapplePoint - transform.position).normalized;
        rb.AddForce(direction * grappleSpeed, ForceMode.Acceleration);
    }

    void StopGrapple()
    {
        isGrappling = false;
    }
}