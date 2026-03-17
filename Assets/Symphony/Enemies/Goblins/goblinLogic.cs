using Symphony.FinalCharacterController;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GoblinLogic : MonoBehaviour {
    public CapsuleCollider goblinCollider;
    public Animator animator;
    public GameObject Player;
    public bool focusOnPlayer = false;

    public float rotationSpeed = 5f;
    public float moveSpeed = 6f;
    public float roamSpeed = 2f;

    public int attackDamage = 2;
    public LayerMask playerLayer;
    public float attackRange = 1.5f;
    public float detectionRange = 10f;

    private Rigidbody rb;
    private GoblinHealth goblinHealth;
    private bool isAttacking = false;
    private bool canDamage = false;
    private bool isRoaming = false;
    private PlayerHealth playerHealth;
    private Vector3 currentRoamDirection;

    private Vector3 spawnPosition; // Store the initial spawn position
    public float roamRadius = 15f; // Maximum roaming distance from spawn point

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        goblinHealth = GetComponent<GoblinHealth>();

        if (Player == null)
        {
            Player = GameObject.FindGameObjectWithTag("Player");
        }

        if (Player != null)
        {
            playerHealth = Player.GetComponent<PlayerHealth>();
        }
        else
        {
            Debug.LogError("Player not found! Make sure the player has the correct tag.");
        }

        spawnPosition = transform.position; // Store the initial spawn position

        float initialDelay = Random.Range(0.5f, 2f);
        Invoke(nameof(StartRoaming), initialDelay);
    }



    void StartRoaming()
    {
        if (!focusOnPlayer)
        {
            StartCoroutine(Roam());
        }
    }

    void Update()
    {
        if (playerHealth == null || playerHealth.isDead) // Stop if player is dead
        {
            focusOnPlayer = false;
            animator.SetBool("isRunning", false);
            return;
        }
        if (goblinHealth.GetCurrentHealth() <= 0) { Die(); return; } // Stop if dead

        float distance = Vector3.Distance(Player.transform.position, transform.position);

        if (focusOnPlayer)
        {
            RotateTowardsPlayer();
            if (distance <= attackRange)
            {
                PerformAttack();
            }
            else if (!isAttacking)
            {
                MoveTowardsPlayer();
                animator.SetBool("isRunning", true);
            }
        }
        else if (distance <= detectionRange) // Start chasing if player is near
        {
            focusOnPlayer = true;
            isRoaming = false;
            StopCoroutine(Roam());
        }
        else if (!focusOnPlayer && !isAttacking && !isRoaming)
        {
            StartCoroutine(Roam());
        }

        if (!focusOnPlayer && !isAttacking && !isRoaming)
        {
            StopCoroutine(Roam());
            StartCoroutine(Roam());
        }

    }

    void RotateTowardsPlayer()
    {
        Vector3 direction = (Player.transform.position - transform.position).normalized;
        Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);
    }

    void RotateTowardsDirection(Vector3 direction)
    {
        if (direction != Vector3.zero)
        {
            Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSpeed);
        }
    }

    void MoveTowardsPlayer()
    {
        rb.MovePosition(transform.position + transform.forward * moveSpeed * Time.deltaTime);
    }

    void PerformAttack()
    {
        if (playerHealth == null || playerHealth.isDead)
        {
            isAttacking = false;
            return;
        }

        if (isAttacking) return; // Prevent overlapping attacks

        isAttacking = true;
        isRoaming = false;
        animator.SetBool("isRunning", false);
        canDamage = true;

        int attackType = Random.Range(0, 3);
        if (attackType == 0)
            animator.SetTrigger("Attack_Horizontal");
        else if (attackType == 1)
            animator.SetTrigger("Attack_Backhand");
        else
            animator.SetTrigger("Attack_Downward");

        StartCoroutine(AttackWithSphereCast());
    }

    public void TakeDamage(int damage)
    {
        goblinHealth.TakeDamage(damage);
    }

    IEnumerator DieRoutine()
    {
        focusOnPlayer = false;
        animator.SetBool("isRunning", false);
        animator.SetTrigger("isDead");
        goblinCollider.enabled = false;

        rb.isKinematic = false; // Allow natural physics (do not set this to true)
        rb.useGravity = true;
        rb.velocity = Vector3.down * 2f; // Apply a slight downward force to prevent floating
        yield return new WaitForSeconds(2f); // Wait for death animation

        rb.isKinematic = true; // Now disable physics before fade
        StartCoroutine(FadeAndDestroy());
    }

    public void Die()
    {
        StartCoroutine(DieRoutine());
    }



    public void ApplyKnockback(Vector3 hitPoint, float knockbackForce)
    {
        if (goblinHealth.GetCurrentHealth() > 0)
        {
            StopCoroutine(Roam()); // Stop roaming immediately
            isRoaming = false;
            focusOnPlayer = false; // Stop chasing during knockback

            Vector3 knockbackDirection = (transform.position - hitPoint).normalized;
            rb.isKinematic = false; // Allow physics to control knockback
            rb.AddForce(knockbackDirection * knockbackForce, ForceMode.Impulse);

            StartCoroutine(ResetMovement());
        }
    }

    public void OnAttackHit()
    {
        if (!canDamage || playerHealth == null || playerHealth.isDead) return; // Guard clause

        Collider[] hitColliders = Physics.OverlapSphere(transform.position, attackRange, playerLayer);

        foreach (Collider hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag("Player"))
            {
                playerHealth.TakeDamage(attackDamage);
                canDamage = false; // Prevent multiple hits in one animation
                break; // Only hit the player once
            }
        }
    }

    IEnumerator ResetMovement()
    {
        yield return new WaitForSeconds(0.5f); // Wait a bit longer before freezing movement
        rb.velocity = Vector3.zero;
        rb.isKinematic = true; // Now re-enable kinematic mode
        if (goblinHealth.GetCurrentHealth() > 0) // If still alive, resume behavior
        {
            focusOnPlayer = true;
            StartCoroutine(Roam());
        }
    }


    IEnumerator AttackWithSphereCast()
    {
        yield return new WaitForSeconds(0.5f); // Animation timing delay

        if (playerHealth == null || playerHealth.isDead) //Check if player is dead before applying damage.
        {
            isAttacking = false;
            yield break; //Exit the coroutine early.
        }

        Collider[] hitColliders = Physics.OverlapSphere(transform.position, attackRange, playerLayer);
        bool hitPlayer = false;

        foreach (Collider hitCollider in hitColliders)
        {
            if (hitCollider.CompareTag("Player") && !hitPlayer)
            {
                playerHealth.TakeDamage(attackDamage); // Damage applied only once
                hitPlayer = true;
                break; // Exit loop after hitting player
            }
        }

        isAttacking = false; // Reset attack state *after* the coroutine finishes
    }


    IEnumerator Roam()
    {
        while (!focusOnPlayer)
        {
            isRoaming = true;
            animator.SetBool("isRunning", true);

            Vector3 roamDirection;
            Vector3 newRoamTarget;

            do
            {
                roamDirection = new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f)).normalized;
                newRoamTarget = transform.position + (roamDirection * roamSpeed * Random.Range(2f, 5f));
            }
            while (Vector3.Distance(newRoamTarget, spawnPosition) > roamRadius); // Ensure target is within roam radius

            float roamTime = Random.Range(2f, 5f);
            float roamStartTime = Time.time;

            while (Time.time - roamStartTime < roamTime && !focusOnPlayer && !isAttacking)
            {
                RotateTowardsDirection(roamDirection);
                transform.position += roamDirection * roamSpeed * Time.deltaTime;

                // If the goblin moves out of the allowed roam radius, stop movement
                if (Vector3.Distance(transform.position, spawnPosition) > roamRadius)
                {
                    break; // Stop moving further
                }

                yield return null;
            }

            animator.SetBool("isRunning", false);
            isRoaming = false;
            yield return new WaitForSeconds(Random.Range(2f, 4f));

            if (!focusOnPlayer)
            {
                StartCoroutine(Roam());
            }
        }
    }
    IEnumerator FadeAndDestroy()
    {
        SkinnedMeshRenderer meshRenderer = GetComponentInChildren<SkinnedMeshRenderer>();
        if (meshRenderer != null)
        {
            Material material = meshRenderer.material;
            Color color = material.color;

            float fadeDuration = 2f;
            for (float t = 0; t < fadeDuration; t += Time.deltaTime)
            {
                color.a = Mathf.Lerp(1, 0, t / fadeDuration);
                material.color = color;
                yield return null;
            }
        }
        Destroy(gameObject);
    }
}
