using Symphony.FinalCharacterController;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem; // For new Input System

public class shootLogic : MonoBehaviour {
    public GameObject fireBallPrefab; // Fireball prefab reference
    public Transform firePoint; // Position where fireball spawns
    public float fireballCooldown = 0.2f; // Time between shots
    public float shootDelay = 1f; // Delay before initiating the shot (in seconds)
    public Camera mainCamera; // Reference to the main camera for getting mouse position in world space

    private PlayerControls playerControls; // Input System Reference
    private bool canShoot = true; // Check if player can shoot
    private PlayerMana playerMana; // Reference to the PlayerMana script

    void Awake()
    {
        playerControls = new PlayerControls();
        playerControls.PlayerActionMap.Magic.performed += ctx => TryShootFireball();
        GameObject player = GameObject.FindWithTag("Player"); // Ensure your Player GameObject has the "Player" tag
        if (player != null)
        {
            playerMana = player.GetComponent<PlayerMana>();
            if (playerMana == null)
            {
                Debug.LogError("PlayerMana component not found on the Player GameObject!");
            }
        }
        else
        {
            Debug.LogError("Player GameObject not found! Make sure it has the 'Player' tag.");
        }
    }

    void OnEnable()
    {
        playerControls.PlayerActionMap.Enable();
    }

    void OnDisable()
    {
        playerControls.PlayerActionMap.Disable();
    }

    void TryShootFireball()
    {
        if (canShoot && playerMana != null && playerMana.ConsumeMana(playerMana.fireballManaCost))
        {
            StartCoroutine(DelayedShoot());
        }
        else
        {
            Debug.Log("Not enough mana to cast fireball!"); // Notify the player if not enough mana
        }
    }

    IEnumerator DelayedShoot()
    {
        canShoot = false; // Disable shooting for now
        yield return new WaitForSeconds(shootDelay); // Wait for the specified delay

        ShootFireball(); // Now initiate the shot
        StartCoroutine(FireCooldown()); // Start the cooldown after the shot
    }

    void ShootFireball()
    {
        if (firePoint == null)
        {
            Debug.LogError("FirePoint is not assigned! Please assign it in the Inspector.");
            return;
        }

        // Get the mouse position in world space
        Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        RaycastHit hit;
        Vector3 targetPosition = ray.origin + ray.direction * 1000f; // Default far distance for aiming

        // Raycast to detect where the mouse is pointing on the ground or other colliders
        if (Physics.Raycast(ray, out hit))
        {
            targetPosition = hit.point;
        }

        // Calculate the direction from the firePoint to the mouse position
        Vector3 shootDirection = (targetPosition - firePoint.position).normalized;

        // Create the fireball and set its rotation
        GameObject fireball = Instantiate(fireBallPrefab, firePoint.position, Quaternion.LookRotation(shootDirection));
        // You can also add velocity to the fireball to make it move if needed (not required by your question, but useful for a more realistic effect)
    }

    IEnumerator FireCooldown()
    {
        yield return new WaitForSeconds(fireballCooldown); // Wait for cooldown time
        canShoot = true; // Allow shooting again after cooldown
    }
}
