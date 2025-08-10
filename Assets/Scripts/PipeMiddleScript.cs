using UnityEngine;

public class PipeMiddleScript : MonoBehaviour
{
    public LogicScript logic;
    public const int BIRD_LAYER = 3; // Reference to the LogicScript to access AddScore method
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>(); // Find the LogicScript in the scene
    }

    // Update is called once per frame
    void Update()
    {

    }
    
    private void OnTriggerEnter2D(Collider2D other) {

        if (other.gameObject.layer == BIRD_LAYER)
        {
            logic.AddScore(1);
        } // Check if the object that entered the trigger is the bird
    }
}
