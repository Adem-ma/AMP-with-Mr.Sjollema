using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms;

public class ponger : MonoBehaviour
{
    public Rigidbody2D rb;
    private float vfX = 0.0f; 
    private float vfY = 0.0f;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        vfX =+ 3f;
        vfY =+ 6f;

        rb.linearVelocity = new Vector2(vfX,vfY);
        
    }

    void Update()
    {
        
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        Debug.Log("war1");

        if (other.gameObject.CompareTag("border"))
        {
            vfY = -vfY;
            Debug.Log("war2");
        }
        if (other.gameObject.CompareTag("stick"))
        {
            vfX = -vfX;
            Debug.Log("war3");
        }
    }
}
