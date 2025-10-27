using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Controller : MonoBehaviour
{
    public float jumpForce = 10.0f;
    public bool isGrounded = true;
    private Rigidbody2D rb;
    public float moveSpeed = 5.0f;
    private Animator animator;
    public int normalspeed;
    public GameObject gameover;
    private void Start()
    {
        moveSpeed = 0f;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

    }

    private void FixedUpdate()
    {
        // Проверка нажатия клавиши прыжка (например, пробела)
        rb.velocity = new Vector2(moveSpeed, rb.velocity.y);



    }

    public void Jump()
    {

        if (isGrounded && normalspeed > 0)
        {
            // Применение силы к Rigidbody для выполнения прыжка
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);

            // Включение анимации прыжка
            animator.SetTrigger("takeof");
            // Установка состояния "не на земле"
            isGrounded = false;
            animator.SetBool("jump_right", true);
            animator.SetBool("jump_left", false);
        }
        else if (isGrounded && normalspeed < 0)
        {
            // Применение силы к Rigidbody для выполнения прыжка
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);

            // Включение анимации прыжка
            animator.SetTrigger("takeof");
            // Установка состояния "не на земле"
            isGrounded = false;
            animator.SetBool("jump_left", true);
            animator.SetBool("jump_right", false);
        }
    }
    // Обработка столкновения с землей
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            // Остановка анимации прыжка
            animator.SetBool("jump_right", false);
            animator.SetBool("jump_left", false);
        }
        if (collision.gameObject.CompareTag("zombie") || collision.gameObject.CompareTag("fire"))
        {
            ToggleTime();
        }
    }
    public void rigt()
    {
        if (moveSpeed >= 0f)
        {
            moveSpeed = normalspeed;
            animator.SetBool("IsWalking", true);
            animator.SetBool("IsWalking_left", false);
        }



    }
    public void left()
    {
        if (moveSpeed <= 0f)
        {
            moveSpeed = -normalspeed;
            animator.SetBool("IsWalking_left", true);
            animator.SetBool("IsWalking", false);
        }



    }
    public void Button_up()
    {
        moveSpeed = 0f;
        animator.SetBool("IsWalking", false);
        animator.SetBool("IsWalking_left", false);
    }
    private void ToggleTime()
    {
        Destroy(this.gameObject);
        Time.timeScale = 0.0f; // Выключить время
        gameover.SetActive(true);

    }
}
