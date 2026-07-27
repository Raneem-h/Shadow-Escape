using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShadowCreature : MonoBehaviour
{
    public Transform player;
    public float speed = 2f;

    private PlayerController playerScript;


    void Start()
    {
        playerScript = player.GetComponent<PlayerController>();
    }

    
    void Update()
    {
        if (!playerScript.isInLight)
        {
            ChasePlayer();
        }
    }

    void ChasePlayer() 
    {
        transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
    
    }

}
