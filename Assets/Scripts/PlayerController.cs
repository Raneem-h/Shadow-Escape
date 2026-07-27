using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private float speed = 3.5f;
   
    private float lastMoveX;
    
    private float lastMoveY;
    
    private bool IsMoving;

    private Animator animator;

    public bool isInLight = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }


    // Update is called once per frame
    void Update()
    {
        CalculateMovement();


        void CalculateMovement()

        {

            float XI = Input.GetAxisRaw("Horizontal");
            float YI = Input.GetAxisRaw("Vertical");

            if (XI != 0) YI = 0;

            animator.SetFloat("moveX", lastMoveX);
            animator.SetFloat("moveY", lastMoveY);
            

            Vector2 direction = new Vector2(XI, YI);

            if (XI != 0 || YI != 0)
            {
                lastMoveX = XI;
                lastMoveY = YI;
                IsMoving = true;
            }
            else
            {
                IsMoving = false;
            }

            transform.Translate(direction * speed * Time.deltaTime);
            
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Light"))
        {
            isInLight = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Light"))
        {
            isInLight = false;
        }
    }
}