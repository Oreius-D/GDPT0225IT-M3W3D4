using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{   
    [SerializeField] float lifetime = 2f;                     //Lifetime of the bullet obj, so it doesn't live forever
    [SerializeField] private AudioClip[] shootSoundClip;      //Shoot sound
    [SerializeField] private AudioClip enemyDeathSoundClip;   //Enemy Death sound

    Rigidbody2D rb; //Enemy RigidBody
    float _speed;   //Enemy Speed
    Vector2 _dir;   //Enemy movement direction

    public float Speed => _speed; //Set enemy speed 

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, lifetime); //Destroy after lifetime
    }

    public void Init(Vector2 direction, float speed)
    {
        //PLay shoot sound
        //SoundFXManager.Instance.PlaySoundFXClip(shootSoundClip, transform, 1f);
        SoundFXManager.Instance.PlayRandomSoundFXClip(shootSoundClip, transform, 1f);

        _dir = direction.normalized;
        _speed = speed;

        //Constant velocity towards enemy
        rb.velocity = _dir * _speed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Check layers for collision
        if (collision.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            //PLay death sound
            SoundFXManager.Instance.PlaySoundFXClip(enemyDeathSoundClip, transform, 1f);

            //
            if(collision.gameObject.TryGetComponent<Enemy>(out Enemy enemy))
            {
                enemy.TakeDamage(1);
            }

            Destroy(gameObject); // distruggi il proiettile
        }
    }
}
