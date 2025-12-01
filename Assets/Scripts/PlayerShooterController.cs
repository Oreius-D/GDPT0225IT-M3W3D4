using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerShooterController : MonoBehaviour
{
    [SerializeField] float fireRate = 1f;        // Shot per seconds
    [SerializeField] float fireRange = 10f;      // Max range
    [SerializeField] Bullet bulletPrefab;        // PREFAB bullet
    [SerializeField] float bulletSpeed = 10f;    // bullet speed

    float nextFireTime = 0.5f; //Wait 0.5s for the first shot

    void Update()
    {
        ShootNearestEnemy(); //We call the shoot function at any frame
    }

    void ShootNearestEnemy()
    {
        //respect fire rate check
        if (Time.time < nextFireTime)
            return;

        //Find nearest enemy
        GameObject target = FindNearestEnemy();
        //check if enemy is found
        if (target == null)
            return;

        //Set next time to shoot
        nextFireTime = Time.time + 1f / fireRate;

        //set player position
        Vector2 myPos = transform.position;
        //set target position
        Vector2 targetPos = target.transform.position;
        //set bullet direction
        Vector2 dir = (targetPos - myPos).normalized;
        
        //Instantiate the bullet and initialize it giving direction and bullet speed
        Bullet b = Instantiate(bulletPrefab, myPos, Quaternion.identity);
        b.Init(dir, bulletSpeed);
    }

    GameObject FindNearestEnemy()
    {
        //Find all the objects tagged with Enemy tag
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        //Initialize the nearest to null
        GameObject nearest = null;

        //Square the minimum distance to easy distance comparisons
        float minDistSq = fireRange * fireRange;

        //Get player position
        Vector2 myPos = transform.position;

        //For each enemy object 
        foreach (GameObject enemy in enemies)
        {
            //if enemy is null or inactive force next iteration
            if (enemy == null || !enemy.activeInHierarchy)
                continue;

            //Compute distance between enemy and player
            float distSq = ((Vector2)enemy.transform.position - myPos).sqrMagnitude;

            //check computed distance with minimum distance. If lower, update variables
            if (distSq < minDistSq)
            {
                minDistSq = distSq;
                nearest = enemy;
            }
        }

        return nearest;
    }
}
