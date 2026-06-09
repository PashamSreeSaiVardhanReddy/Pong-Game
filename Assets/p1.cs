using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class p1 : MonoBehaviour
{
    public float speed=5f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        bool isPressingUp = Input.GetKey(KeyCode.W);
        bool isPressingDown = Input.GetKey(KeyCode.S);
        if(isPressingUp==true)
        {
            transform.Translate(Vector2.up*Time.deltaTime*speed);
        }
        if(isPressingDown==true) {
            transform.Translate(Vector2.down*Time.deltaTime*speed);
        }
    }
}
