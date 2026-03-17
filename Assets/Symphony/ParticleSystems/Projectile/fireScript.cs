using UnityEngine;

public class fireScript : MonoBehaviour {
    public Rigidbody rb;
    public int speed = 10;
    public GameObject fireballHit;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        rb.velocity = transform.forward * speed;
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag != "Player")
        {
            Instantiate(fireballHit, transform.position, transform.rotation);
            Destroy(gameObject); // Destroy the fireball on impact

            if (other.gameObject.tag == "Goblin")
            {
                GoblinLogic gl = other.gameObject.GetComponent<GoblinLogic>();
                if (gl != null)
                {
                    gl.TakeDamage(10); // Use a separate TakeDamage function in GoblinLogic
                    gl.ApplyKnockback(transform.position, 3f);
                }
            }
        }
    }
}