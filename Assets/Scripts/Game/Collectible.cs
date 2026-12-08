using UnityEngine;

public class Collectible : MonoBehaviour
{
    public string itemType = "Pearl"; // В инспекторе для жемчуга ставим "Pearl", для пузыря "Bubble"
    public int scoreValue = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager gm = FindAnyObjectByType<GameManager>();
            if (gm != null)
            {
                gm.AddScore(itemType, scoreValue);
            }

            // Добавляем звук сбора в зависимости от типа предмета
            if (AudioManager.instance != null)
            {
                if (itemType == "Pearl")
                    AudioManager.instance.PlaySFX(AudioManager.instance.pearlSound);
                else if (itemType == "Bubble")
                    AudioManager.instance.sfxSource.PlayOneShot(AudioManager.instance.bubbleSound, 3f);
            }

            Destroy(gameObject);
        }
    }
}