using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
public class PlayerInteractive : MonoBehaviour
{
    public static Action CollectCoin;
    public static Action DeathPlayer;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        if(collision.gameObject.CompareTag("Obstacle"))
        {
            DeathPlayer?.Invoke();
        }     
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Coin"))
        {
            CollectCoin?.Invoke();
            Destroy(collision.gameObject);
        }
    }
}