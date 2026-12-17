using NUnit.Framework;
using System.Collections.Generic;
using Unity.Cinemachine;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using static UnityEngine.LowLevelPhysics2D.PhysicsShape;

public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;

    [Header("Movement Properties")]
    [SerializeField] private float movementSpeed = 5f;
    [SerializeField] private float deceleration = 7f;
    [SerializeField] private float timeAtMaxSpeed = 2f;
    private float maxSpeedTimer = 0f;
    [SerializeField] private List<float> maxSpeeds = new List<float>();
    private int currentMaxSpeed = 0;
    [SerializeField] private GameObject paintSplatter;
    [Tooltip("How long the player is stunned when taking damage/being hit by an enemy")]
    [SerializeField] private float stunTimeOnHit = 0.25f;

    public PlayerInputActions playerControls;
    private InputAction move;
    private InputAction slow;
    public InputAction grapple;
    private InputAction kick;
    private InputAction hone;
    private InputAction pause;
    private bool paused = false;

    [Header("References")]
    [SerializeField] private GrapplingGun grapplingGun;
    public Animator animatior;
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject settingsMenu;

    [Header("Wall Kick")]
    [SerializeField] private float coyoteTime = 0.2f;
    [SerializeField] private float kickRange = 3f;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float wallKickGraceTime = 0.3f;
    private float wallKickGraceTimer = 0f;
    public float kickBufferCounter;

    [Header("Speed")]
    private float horizontalInput;
    public float currentSpeed;

    [SerializeField] private float turnSpeed = 5f;
    private float targetAngle;
    private bool isTurning;

    [Header("Camera")]
    [SerializeField] private CameraController cameraController;
    private bool floorCleared = false;
    private bool isSettingsOpen = false;

    public float CurrentSpeed => currentSpeed;
    public int CurrentMaxSpeed => currentMaxSpeed;

    private float curElapsedTimeStunned = 0.0f;

    public float WallKickTimer => wallKickGraceTimer;

    public bool isGrappling;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (grapplingGun == null)
            grapplingGun = GetComponentInChildren<GrapplingGun>();

        playerControls = new PlayerInputActions();
        move = playerControls.Player.Move;
        grapple = playerControls.Player.Grapple;
        kick = playerControls.Player.Kick;
        hone = playerControls.Player.Hone;
        pause = playerControls.Player.Pause;
        slow = playerControls.Player.Slow;

        curElapsedTimeStunned = stunTimeOnHit;

        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    private void OnEnable()
    {
        move.Enable();
        slow.Enable();
        grapple.Enable();
        kick.Enable();
        hone.Enable();
        pause.Enable();
    }

    private void OnDisable()
    {
        move.Disable();
        slow.Disable();
        grapple.Disable();
        kick.Disable();
        hone.Disable();
        pause.Disable();
    }

    private void Update()
    {
        if (curElapsedTimeStunned >= stunTimeOnHit)
        {
            horizontalInput = move.ReadValue<float>();

            if (kick.WasPressedThisFrame())
                TryWallKick();

            if (grapplingGun == null)
                return;

            if (grapple.WasPressedThisFrame() && !grapplingGun.IsHoldingEnemy)
                grapplingGun.SetGrapplePoint();

            if (grapple.WasPressedThisFrame() && grapplingGun.IsHoldingEnemy)
                grapplingGun.ThrowEnemy();

            if (grapple.WasReleasedThisFrame())
                grapplingGun.StopGrapple();

            if (hone.IsPressed())
                SetHoneTarget();

            if (hone.WasReleasedThisFrame())
                isTurning = false;

            if (pause.WasPressedThisFrame())
                PauseGame();
        }
        else
        {
            curElapsedTimeStunned += Time.deltaTime;
        }
    }

    private void FixedUpdate()
    {
        kickBufferCounter = Mathf.Max(0f, kickBufferCounter - Time.fixedDeltaTime);

        if (wallKickGraceTimer > 0f)
        {
            wallKickGraceTimer -= Time.fixedDeltaTime;

            if (wallKickGraceTimer <= 0f)
            {
                wallKickGraceTimer = 0f;
                if (currentSpeed > 2f)
                    TriggerCameraShake(currentSpeed / 15f);
                StopMovement();
            }
            else
            {
                rb.linearVelocity = Vector2.zero;
                return;
            }
        }

        if (curElapsedTimeStunned >= stunTimeOnHit)
        {
            if (slow.IsPressed())
            {
                // Decelerate when holding S
                currentSpeed = Mathf.MoveTowards(
                    currentSpeed,
                    0f,
                    deceleration * Time.fixedDeltaTime);
            }
            else if (horizontalInput > 0)
            {
                // Accelerate when holding W
                currentSpeed = Mathf.MoveTowards(
                    currentSpeed,
                    maxSpeeds[currentMaxSpeed],
                    movementSpeed * Time.fixedDeltaTime);
            }

            // If neither key is pressed, maintain currentSpeed.

            animatior.SetFloat("Speed", currentSpeed);

            if (currentSpeed == maxSpeeds[currentMaxSpeed])
            {
                maxSpeedTimer += Time.fixedDeltaTime;

                if (maxSpeedTimer >= timeAtMaxSpeed && currentMaxSpeed < maxSpeeds.Count - 2)
                {
                    currentMaxSpeed++;
                    maxSpeedTimer = 0f;
                }

            }
            else
                maxSpeedTimer = 0f;

            if (currentMaxSpeed > 0 && currentSpeed < maxSpeeds[currentMaxSpeed - 1])
                currentMaxSpeed--;

            if (grapplingGun != null && grapplingGun.IsOrbiting)
            {
                isTurning = false;
                return;
            }

            if (isTurning)
            {
                float nextAngle = Mathf.MoveTowardsAngle(rb.rotation, targetAngle, turnSpeed * Time.fixedDeltaTime);

                rb.MoveRotation(nextAngle);

                if (Mathf.Abs(Mathf.DeltaAngle(rb.rotation, targetAngle)) < 0.1f)
                    isTurning = false;
            }

            rb.linearVelocity = (Vector2)transform.right * currentSpeed;
        }
    }

    public bool IsGrappleHeld()
    {
        return grapple.IsPressed();
    }

    public void StopMovement()
    {
        currentSpeed = 0f;
        currentMaxSpeed = 0;
        maxSpeedTimer = 0f;

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
    }

    public void Boost()
    {
        //currentSpeed *= boostAmount;
        //rb.linearVelocity *= boostAmount;
        //rb.angularVelocity *= boostAmount;

        if (currentMaxSpeed < maxSpeeds.Count - 1)
        {
            currentMaxSpeed++;
            currentSpeed = maxSpeeds[currentMaxSpeed];
            maxSpeedTimer = 0f;
        }
    }

    public void Slow()
    {
        //currentSpeed *= boostAmount;
        //rb.linearVelocity *= boostAmount;
        //rb.angularVelocity *= boostAmount;

        if (currentMaxSpeed > 0)
        {
            currentMaxSpeed--;
            currentSpeed = maxSpeeds[currentMaxSpeed];
            maxSpeedTimer = 0f;
        }
    }

    private void WallKick(Vector2 wallNormal)
    {
        Vector2 facingDirection = transform.right;
        Vector2 newDirection = Vector2.Reflect(facingDirection, wallNormal);

        float angle = Mathf.Atan2(newDirection.y, newDirection.x) * Mathf.Rad2Deg;

        rb.rotation = angle;
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        kickBufferCounter = coyoteTime;
    }

    public void HitByEnemy()
    {
        curElapsedTimeStunned = 0.0f;
        StopMovement();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        HandleWallCollision(collision);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        HandleWallCollision(collision);
    }

    private void HandleWallCollision(Collision2D collision)
    {
        if ((wallLayer.value & (1 << collision.gameObject.layer)) == 0)
            return;

        if (kickBufferCounter > 0f)
            return;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (Vector2.Dot(transform.right, contact.normal) < -0.5f)
            {
                if (wallKickGraceTimer <= 0f && currentSpeed > 0f)
                {
                    wallKickGraceTimer = wallKickGraceTime;
                }

                return;
            }
        }
    }

    private void TryWallKick()
    {
        Vector2 forward = transform.right;

        CircleCollider2D circle = GetComponent<CircleCollider2D>();
        float radius = circle.radius * Mathf.Max(Mathf.Abs(transform.lossyScale.x), Mathf.Abs(transform.lossyScale.y)) * 0.8f;

        RaycastHit2D hit = Physics2D.CircleCast(circle.bounds.center, radius, forward, kickRange, wallLayer);
        RaycastHit2D hitEnemy = Physics2D.CircleCast(circle.bounds.center, radius, forward, kickRange, enemyLayer);

        if (hitEnemy.collider != null)
        {
            if (hitEnemy.collider.gameObject.GetComponentInParent<KickableEnemy>() != null)
            {
                hitEnemy.collider.gameObject.GetComponentInParent<KickableEnemy>().Launch(transform.right, Mathf.Max(5.0f,currentSpeed), hitEnemy);
            }
            animatior.SetTrigger("Kicked");
        }

        if (hit.collider == null)
            return;

        wallKickGraceTimer = 0f;

        animatior.SetTrigger("Kicked");

        if (grapplingGun != null && grapplingGun.IsOrbiting)
            grapplingGun.ReverseOrbitDirection();
        else
            WallKick(hit.normal);
    }

    private void SetHoneTarget()
    {
        if (Mouse.current == null || mainCamera == null)
            return;

        Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        Plane gamePlane = new Plane(Vector3.forward, Vector3.zero);

        if (!gamePlane.Raycast(ray, out float distance))
            return;

        Vector2 direction = (Vector2)ray.GetPoint(distance) - rb.position;

        if (direction.sqrMagnitude < 0.0001f)
            return;

        targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        isTurning = true;
    }

    public void TriggerCameraShake(float intensity)
    {
        cameraController.TriggerCameraShake(intensity);
    }

    public void StartWallKickGrace()
    {
        wallKickGraceTimer = wallKickGraceTime;
    }

    public void PauseGame()
    {
        if (paused && !isSettingsOpen)
        {
            paused = false;
            Time.timeScale = 1f;
            pauseMenu.GameObject().SetActive(paused);
        }
        else
        {
            paused = true;
            Time.timeScale = 0;
            if (!isSettingsOpen)
                pauseMenu.GameObject().SetActive(paused);
        }
    }

    public void SettingsMenu(bool open)
    {
        if (open)
        {
            isSettingsOpen = false;
            pauseMenu.GameObject().SetActive(true);
            settingsMenu.gameObject.SetActive(false);
        }
        else
        {
            isSettingsOpen = true;
            pauseMenu.GameObject().SetActive(false);
            settingsMenu.gameObject.SetActive(true);
        }
    }

    public void QuitToMainMenu(string scene)
    {
        if (paused)
        {
            Time.timeScale = 1f;
        }

        SceneManager.LoadScene(scene);
    }

    public void FloorClear(float finalCameraPosition)
    {
        if (floorCleared)
            return;

        floorCleared = true;

        cameraController.FloorClear(finalCameraPosition);
    }
}