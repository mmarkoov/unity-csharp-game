using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 4;
    public int currentHealth;
    public HaelthBar healthBar;

    private Animator anim;
    private bool dead;

    void Start()
    {
        currentHealth = maxHealth;
        anim = GetComponent<Animator>();
    }

    public void TakeDamage(int damage)
    {
        if (currentHealth > 0)
        {
            anim.SetTrigger("hurt");
            currentHealth -= damage;
            healthBar.SetHealth(currentHealth);
            if (currentHealth <= 0 && !dead)
            {
                anim.SetTrigger("die");

                //Player
                if (GetComponent<PlayerMovement>() != null)
                    GetComponent<PlayerMovement>().enabled = false;

                //Enemy
                if(GetComponentInParent<EnemyPatrol>() != null)
                    GetComponentInParent<EnemyPatrol>().enabled = false;
                
                if (GetComponent<Enemy>() != null)
                    GetComponent<Enemy>().enabled = false;
                dead = true;
            }
        }
    }

    void Die()
    {
        anim.SetTrigger("die");
        GetComponent<PlayerMovement>().enabled = false;
        dead = true;
        // You can add additional death-related logic here
    }

    // Animation event called at the end of the hurt animation
    public void OnHurtAnimationEnd()
    {
        Debug.Log("Hurt animation ended."); // Check if this message appears in the console
        anim.ResetTrigger("hurt");
    }
    
}
