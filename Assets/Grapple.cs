using UnityEngine;

public class Grapple : MonoBehaviour
{
    public Transform cameraTransform;
    public float maxDistance = 50f;
    public float grappleSpeed = 20f;

    private Vector3 grapplePoint;
    private bool isGrappling = false;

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

        if (Physics.Raycast(cameraTransform.position, cameraTransform.forward, out hit, maxDistance))
        {
            grapplePoint = hit.point;
            isGrappling = true;
        }
    }

    void MoveToPoint()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            grapplePoint,
            grappleSpeed * Time.deltaTime
        );
    }

    void StopGrapple()
    {
        isGrappling = false;
    }
}