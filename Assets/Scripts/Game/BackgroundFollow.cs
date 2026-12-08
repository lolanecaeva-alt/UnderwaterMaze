using UnityEngine;

public class BackgroundFollow : MonoBehaviour
{
    public Transform cameraTransform;
    private SpriteRenderer sr;

    void Start()
    {
        if (cameraTransform == null) cameraTransform = Camera.main.transform;
        sr = GetComponent<SpriteRenderer>();

        // Делаем фон огромным, чтобы он точно перекрывал любой экран
        transform.localScale = new Vector3(100, 100, 1);
    }

    void LateUpdate()
    {
        if (cameraTransform == null) return;

        // Фон всегда следует за камерой по X и Y
        transform.position = new Vector3(cameraTransform.position.x, cameraTransform.position.y, transform.position.z);

        // Автоматически подстраиваем размер под экран
        float height = Camera.main.orthographicSize * 2f;
        float width = height * Camera.main.aspect;

        // Добавляем запас, чтобы не было краев
        transform.localScale = new Vector3(width * 2f, height * 2f, 1);
    }
}