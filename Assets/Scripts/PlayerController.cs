using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float playerSpeed = 10f;
    [SerializeField] private float rotSpeed = 90f;

    [SerializeField] private int healthSetter = 10;
    private int health;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        health = healthSetter;
    }

    // Update is called once per frame
    void Update()
    {
        if (health > 0)
        {
            //player can only move when healthis above 0
            float rotX = Input.GetAxis("Horizontal");
            float moveY = Input.GetAxis("Vertical");
            Vector3 move = new Vector3(0f, moveY, 0f);
            transform.Translate(move * playerSpeed * Time.deltaTime);

            transform.Rotate(0f, 0f, -rotX * rotSpeed * Time.deltaTime);
        }

        //if health is below 0 player can not move


    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("Collision with: " + collision.gameObject.name);
        //when colliding with obstacle tagged object, remove one hp
        if (collision.collider.CompareTag("Obstacle"))
        {
            health -= 1;
            Debug.Log("Hit! Health = " + health);
            if (health <= 0)
            {
                Debug.Log("Game Over!");
            }
        }
    }
}
