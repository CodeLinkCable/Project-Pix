using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 15f;

    private PlayerInputActions inputActions;
    private Vector2 moveInput;
    private Rigidbody2D rb;
    public GameObject tower;
    public GameObject towerPlacement;
    public bool isOnPath;
    private void Awake()
    {
        inputActions = new PlayerInputActions();
        rb = GetComponent<Rigidbody2D>();
        towerPlacement = GetComponentInChildren<TowerPlacer>().gameObject;
    }

    private void OnEnable()
    {
        inputActions.Player.Enable();

        inputActions.Player.Move.performed += OnMove;
        inputActions.Player.Move.canceled += OnMove;
        inputActions.Player.PlaceTower.performed += PlaceTower;

    }

    private void OnDisable()
    {
        inputActions.Player.Move.performed -= OnMove;
        inputActions.Player.Move.canceled -= OnMove;
        inputActions.Player.PlaceTower.performed -= PlaceTower;
        inputActions.Player.Disable();
    }

    private void PlaceTower(InputAction.CallbackContext context)
    {
        if (isOnPath)
        {
            Debug.Log("Can't place on path!");
            return;
        }

        Instantiate(tower, towerPlacement.transform.position, Quaternion.identity);
    }
    private void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        Vector2 movement = moveInput * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + movement);
    }

    private void Update()
    {
        RotatePlayer();
    }

    private void RotatePlayer()
    {
        if (moveInput == Vector2.zero) return;

        float angle = Mathf.Atan2(moveInput.y, moveInput.x) * Mathf.Rad2Deg;

        // Snap to 8 directions (45° increments)
        float snappedAngle = Mathf.Round(angle / 45f) * 45f;

        Quaternion targetRotation = Quaternion.Euler(0, 0, snappedAngle);

        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.GetComponent<Path>() != null)
        {
            isOnPath = true;
        }
    }

    void OnTriggerExit2D(Collider2D col)
    {
        if (col.gameObject.GetComponent<Path>() != null)
        {
            isOnPath = false;
        }
    }
}