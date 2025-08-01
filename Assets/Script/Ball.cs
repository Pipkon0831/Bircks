using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour
{

    public float speed;
    public new Rigidbody2D rb  {   get; private set; }

    private void Awake()
    {
        this.rb = GetComponent<Rigidbody2D>();
    }
    void Start()
    {
        Invoke(nameof(Shoot), 1f);
    }


    void Shoot()
    {
        Vector2 force = Vector2.zero;
        force.x = Random.Range(-1f, 1f);
        force.y = -1f;
        this.rb.AddForce(force.normalized * speed);
    }

    void Update()
    {
        
    }
}
