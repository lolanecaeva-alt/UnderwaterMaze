using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 movement;
    private float currentRotation = 0f;
    private float currentScaleX = 1f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        currentScaleX = Mathf.Abs(transform.localScale.x);
    }

    void Update()
    {
        movement = Vector2.zero;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) movement.y = 1;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) movement.y = -1;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) movement.x = 1;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) movement.x = -1;
        }

        if (movement.sqrMagnitude > 1) movement.Normalize();

        if (movement.x != 0 || movement.y != 0)
        {
            if (movement.x > 0.1f) { currentRotation = 0f; currentScaleX = -Mathf.Abs(currentScaleX); }
            else if (movement.x < -0.1f) { currentRotation = 0f; currentScaleX = Mathf.Abs(currentScaleX); }
            else if (movement.y > 0.1f) { currentRotation = -90f; currentScaleX = Mathf.Abs(currentScaleX); }
            else if (movement.y < -0.1f) { currentRotation = 90f; currentScaleX = Mathf.Abs(currentScaleX); }

            transform.rotation = Quaternion.Euler(0, 0, currentRotation);
            transform.localScale = new Vector3(currentScaleX, Mathf.Abs(transform.localScale.y), transform.localScale.z);
        }

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Attack();
        }

        // Если рыбка поднялась выше 28-й клетки (выход наверху) — она победила!
        if (transform.position.y > 28f)
        {
            GameManager gm = FindAnyObjectByType<GameManager>();
            if (gm != null)
            {
                gm.WinGame();
                transform.position = new Vector3(transform.position.x, 28f, transform.position.z);
            }
        }
    }

    void Attack()
    {
        Vector2 attackDir = Vector2.zero;
        if (currentRotation == 0f && currentScaleX > 0) attackDir = Vector2.left;
        else if (currentRotation == 0f && currentScaleX < 0) attackDir = Vector2.right;
        else if (currentRotation == -90f) attackDir = Vector2.up;
        else if (currentRotation == 90f) attackDir = Vector2.down;

        Vector2 attackPoint = (Vector2)transform.position + attackDir * 0.8f;

        // Звук удара (используем пузырь как "бульк" от удара)
        if (AudioManager.instance != null)
            AudioManager.instance.sfxSource.PlayOneShot(AudioManager.instance.bubbleSound, 3f);

        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint, 0.5f);

        foreach (var hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                Enemy enemyScript = hit.GetComponent<Enemy>();
                if (enemyScript != null)
                {
                    enemyScript.TakeDamage(1);
                }
            }
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = movement * moveSpeed;
    }
}