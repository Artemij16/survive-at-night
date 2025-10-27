using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class zombie1 : MonoBehaviour
{
    private Rigidbody2D rb;
    public float normalspeed;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.velocity = new Vector2(-normalspeed, rb.velocity.y);
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("fire"))
        {
            Destroy(this.gameObject);
        }
    }
}
