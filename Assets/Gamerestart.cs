using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Gamerestart : MonoBehaviour
{
    // Tag of the ball GameObject that should trigger a restart.
    // Set the ball's tag in the Inspector (default: "Ball"). If left empty, any collider will trigger.
    public string ballTag = "Ball";

    // If true the whole scene will be reloaded on trigger. If false, the ball will be
    // respawned (position reset to origin and velocity reinitialized).
    public bool reloadScene = false;

    // Speed to use when respawning the ball. If you want the ball script to control
    // speed, leave this in sync with that value or set reloadScene = true.
    public float startSpeed = 5f;

    // This script should be attached to the empty GameObject which has a 2D Collider
    // with "Is Trigger" enabled. When the ball enters the trigger, the scene reloads.
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other == null) return;

        if (string.IsNullOrEmpty(ballTag) || other.CompareTag(ballTag))
        {
            if (reloadScene)
            {
                RestartGame();
            }
            else
            {
                RespawnBall(other.gameObject);
            }
        }
    }

    void RespawnBall(GameObject ballObj)
    {
        if (ballObj == null) return;

        // If the ball has a 'ball' component, use its ResetBall so behavior is centralized.
        var ballComp = ballObj.GetComponent<ball>();
        if (ballComp != null)
        {
            ballComp.ResetBall(startSpeed);
            return;
        }

        // Fallback: reset transform and rigidbody directly
        ballObj.transform.position = Vector3.zero;
        var rb = ballObj.GetComponent<Rigidbody2D>();
        if (rb == null) return;
        rb.velocity = Vector2.zero;
        bool isRight = Random.value >= 0.5f;
        float xVelocity = isRight ? 1f : -1f;
        float yVelocity = Random.Range(-1f, 1f);
        rb.velocity = new Vector2(xVelocity * startSpeed, yVelocity * startSpeed);
    }

    void RestartGame()
    {
        // Reload the currently active scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
