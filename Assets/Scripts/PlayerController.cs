using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 5f;// velocità di movimento
    private Rigidbody2D rb;// riferimento al Rigidbody2D
    private Vector2 input;// input da tastiera

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Prendo l’input da tastiera
        float moveX = Input.GetAxisRaw("Horizontal");   // A/D o Frecce sinistra/destra
        float moveY = Input.GetAxisRaw("Vertical");     // W/S o Frecce su/giù

        input = new Vector2(moveX, moveY).normalized;   // normalizzo per avere velocità costante in diagonale
    }

    void FixedUpdate()
    {
        // Calcolo la nuova posizione
        Vector2 newPos = rb.position + input * speed * Time.fixedDeltaTime;

        // Muovo il rigidbody
        rb.MovePosition(newPos);
    }
}
