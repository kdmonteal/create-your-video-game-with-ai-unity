using UnityEngine;
using UnityEngine.InputSystem;

public class Counter : MonoBehaviour
{
    // Variables: they store data
    [SerializeField] int score = 0;            // whole number
    [SerializeField] float speed = 2.5f;       // decimal (needs an f)
    bool gameActive = true;                     // true or false
    string playerName = "Arepa";                // text

    SpriteRenderer sr; // reference to another component

    // Start: runs once, at the beginning
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        Debug.Log("Hello, " + playerName);
    }

    // Update: runs every frame
    void Update()
    {
        if (!gameActive) return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            AddPoints(10);
        }
    }

    // Custom function: a reusable block
    void AddPoints(int amount)
    {
        score += amount;
        Debug.Log("Score: " + score);

        if (score >= 50)
        {
            gameActive = false;
            if (sr != null) sr.color = Color.green;
            Debug.Log("You win!");
        }
    }
}
