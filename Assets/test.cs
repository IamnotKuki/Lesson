using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class test : MonoBehaviour
{
    public string playerName = "Loshpedik";
    public float speed = 5f;
    // Start is called before the first frame update
    void Start()
    {
        gameObject.name = playerName;

    }

    // Update is called once per frame
    void Update()
    {
        Vector3 direction = Vector3.zero;

        direction.x = Input.GetAxisRaw("Horizontal") * speed;
        direction.y = Input.GetAxisRaw("Vertical") * speed;
        transform.position = transform.position + direction * Time.deltaTime;


        //transform.position = transform.position + direction * Time.deltaTime;

        Debug.Log(transform.position);
    }
}
