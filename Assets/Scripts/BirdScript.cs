using UnityEngine;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D rb;
    public float jumpForce; // Force applied when the bird jumps
    public LogicScript logic;

    public bool birdAlive = true; // Reference to the LogicScript to access AddScore method
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && birdAlive)
        {
            Debug.Log("Jump!"); // Log a message when the space key is pressed
            rb.linearVelocity = Vector2.up * jumpForce; // Apply an upward force to the bird
        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        logic.GameOver(); // Call the GameOver method from LogicScript when the bird collides with something
        birdAlive = false;
        Debug.Log("Game Over!"); // Log a message when the game is over
    }
}
