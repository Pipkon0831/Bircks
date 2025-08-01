using System.Collections;
using System.Collections.Generic;
using UnityEditor.Build.Content;
using UnityEngine;

public class Bricks : MonoBehaviour
{

    public SpriteRenderer spriteRenderer  {  get; private set; }

    public Sprite[] states;  
    public int life  {  get; private set; }

    public bool unbreakable;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }


    void Start()
    {
        if (!unbreakable)
        {
            life = states.Length;
            spriteRenderer.sprite = states[life - 1];
        }
        
    }

    void Update()
    {
        
    }

    private void Hit()
    {
        if (unbreakable)
        {
            return;
        }
        life-=2;

        if (life <= 0)
        {
            gameObject.SetActive(false);
        }
        else
        {
            spriteRenderer.sprite = states[life - 1];
        }

    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name == "Ball")
        {
            Hit();
        }
    }
}
