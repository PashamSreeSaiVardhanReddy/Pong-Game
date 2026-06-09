using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ball : MonoBehaviour
{
    public Rigidbody2D rb;
    public float startSpeed = 5f;
    // Start is called before the first frame update
    void Start()
    {
        ResetBall(startSpeed);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // Reset ball position to center and give a new random velocity
    public void ResetBall(float speed)
    {
        if (transform != null)
            transform.position = Vector3.zero;

        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (rb == null) return;

        bool isRight = Random.value >= 0.5f;
        float xVelocity = isRight ? 1f : -1f;
        float yVelocity = Random.Range(-1f, 1f);
        rb.velocity = new Vector2(xVelocity * speed, yVelocity * speed);
    }
}
