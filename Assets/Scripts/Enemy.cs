using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float speed; //Enemy Speed
    [SerializeField] private PlayerController player; //Player controller

    [SerializeField] float health, maxHealth = 3f; //Variables for enemy health

    Rigidbody2D rb; //Enemy rigidBody

    void Awake()
    {
        //Instantiate variables
        player = FindObjectOfType<PlayerController>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        health = maxHealth; //Set health to maxHealth
    }

    void Update()
    {
        //Check if player is dead
        if (player == null)
        {
            //Set rigid body velocity to zero
            if (rb != null)
                rb.velocity = Vector2.zero;
            return;
        }

        //Function to enemy movement
        EnemyMovement();
    }

    void EnemyMovement()
    {
        //Take enemy and player position
        Vector2 enemyPos = rb != null ? rb.position : (Vector2)transform.position;
        Vector2 playerPos = player.transform.position;

        //Calculate new position for enemies
        Vector2 newPos = Vector2.MoveTowards(enemyPos, playerPos, speed * Time.deltaTime);

        //Make enemies move towards player
        if (rb != null)
            rb.MovePosition(newPos);
        else
            transform.position = newPos;
    }

    public void TakeDamage(float damageAmount)
    {
        health -= damageAmount; //Inflict damage to enemy

        //If dead, destroy object
        if (health <= 0)
        {
            Destroy(gameObject);
        }    
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //Get player controller on collision object
        PlayerController p = collision.gameObject.GetComponent<PlayerController>();

        if (p != null)
        {
            //Destroy player controller gameObject (player)
            Destroy(p.gameObject);

            //Set player to null, otherwise
            player = null;

            //Stop enemy movement
            if (rb != null)
                rb.velocity = Vector2.zero;
        }
    }
}
