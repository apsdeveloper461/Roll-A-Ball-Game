using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    // Count Text 
    public TMP_Text countText;
    //win Text
    public TMP_Text winText;

    // As player is rigid bod so we need to hold it refernce
    private Rigidbody rb;
    // count score of the player
    private int score = 0;
    // Speed multiplier to make the ball actually move
    public float speed = 10f;

    // Hold the value of x and Y movement
    private float movementX;
    private float movementY;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // on start we hold the player in rigidbody reference
        rb = GetComponent<Rigidbody>();
        // on start reset the score to 0
        score = 0;
        SetCountText();
        winText.gameObject.SetActive(false);

    }

    // override the On Move Behviour of Player
    void OnMove(InputValue movementValue)
    {
        // Get the Movement Value of x and y and store in vector2
        Vector2 movementVector = movementValue.Get<Vector2>();

        movementX = movementVector.x;
        movementY = movementVector.y;



    }

    // Update is called once per frame 
    void FixedUpdate()
    {

        // We need to adjust the Y to 0 beacuse it means up/down, so only update x and z
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        // Multiply the movement by your speed variable
        rb.AddForce(movement * speed);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the player collides with an object tagged as "Pick Up"
        if (other.gameObject.CompareTag("Pickup"))
        {
            // Deactivate the Pick Up object
            other.gameObject.SetActive(false);

            // Increment the score
            score++;
            SetCountText();
        }
    }


    void SetCountText()
    {
        // Update the count text to show the current score
        countText.text = "Count: " + score.ToString();
        if(score > 14)
        {
            winText.gameObject.SetActive(true);
        }
    }
}


