using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float moveSpeed = 1.5f;
    public int damage = 1;
    public int health = 2;

    private Vector2 targetPos;
    private bool isMoving = false;
    private Vector2 currentDirection;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        targetPos = transform.position;
        currentDirection = (Random.Range(0, 2) == 0) ? Vector2.right : Vector2.left;
    }

    void Update()
    {
        if (!isMoving)
        {
            ChooseDirection();
        }

        transform.position = Vector2.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);

        if (Vector2.Distance(transform.position, targetPos) < 0.05f)
        {
            isMoving = false;
        }
    }

    void ChooseDirection()
    {
        Vector2 checkPos = (Vector2)transform.position + currentDirection * 1.0f;
        Collider2D[] colliders = Physics2D.OverlapCircleAll(checkPos, 0.2f);
        bool pathBlocked = false;

        foreach (var col in colliders)
        {
            if (col.CompareTag("Wall") || col.name.Contains("Wall_"))
            {
                pathBlocked = true;
                break;
            }
        }

        if (pathBlocked)
        {
            System.Collections.Generic.List<Vector2> freeDirections = new System.Collections.Generic.List<Vector2>();
            Vector2[] allDirs = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };

            foreach (var dir in allDirs)
            {
                if (dir == -currentDirection) continue;

                Vector2 testPos = (Vector2)transform.position + dir * 1.0f;
                Collider2D[] hits = Physics2D.OverlapCircleAll(testPos, 0.2f);
                bool isFree = true;

                foreach (var hit in hits)
                {
                    if (hit.CompareTag("Wall") || hit.name.Contains("Wall_"))
                    {
                        isFree = false;
                        break;
                    }
                }

                if (isFree) freeDirections.Add(dir);
            }

            if (freeDirections.Count > 0)
            {
                currentDirection = freeDirections[Random.Range(0, freeDirections.Count)];
            }
            else
            {
                currentDirection = -currentDirection;
            }
        }

        targetPos = (Vector2)transform.position + currentDirection * 1.0f;
        isMoving = true;
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        StartCoroutine(FlashRed());
        if (health <= 0) Destroy(gameObject);
    }

    System.Collections.IEnumerator FlashRed()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        Color original = sr.color;
        sr.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        sr.color = original;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerHealth ph = collision.gameObject.GetComponent<PlayerHealth>();
            if (ph != null) ph.TakeDamage(damage);
        }
    }
}