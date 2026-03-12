using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed;
    public float aumento;
    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        bool sprint = Input.GetKey(KeyCode.LeftShift);
        if (vertical > 0)
        {
            speed += aumento * Time.deltaTime;
        }
        else
        {
            speed -= aumento * Time.deltaTime;
            if (speed <= 5)
            {
                speed = 5;
            }
        }

        Vector3 movement = new Vector3(horizontal, 0f, vertical);

        transform.Translate(movement * speed * Time.deltaTime);
    }


}
