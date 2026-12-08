using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    private int currentHealth;
    private bool isInvulnerable = false;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (isInvulnerable) return;

        currentHealth -= amount;
        Debug.Log("Здоровье рыбки: " + currentHealth);

        // Звук потери жизни
        if (AudioManager.instance != null)
            AudioManager.instance.PlaySFX(AudioManager.instance.lifeLost);

        // Сообщаем GameManager, что жизнь потеряна
        GameManager gm = FindAnyObjectByType<GameManager>();
        if (gm != null)
        {
            gm.UpdateHearts(currentHealth);
        }

        StartCoroutine(FlashRed());

        if (currentHealth <= 0)
        {
            Debug.Log("Рыбка погибла!");
            if (gm != null) gm.GameOver_Life();
            gameObject.SetActive(false);
        }
    }

    System.Collections.IEnumerator FlashRed()
    {
        isInvulnerable = true;
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        Color original = sr.color;

        for (int i = 0; i < 3; i++)
        {
            sr.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            sr.color = original;
            yield return new WaitForSeconds(0.1f);
        }
        isInvulnerable = false;
    }
}