using UnityEngine;
using UnityEngine.Events;

public class ObstacleItem : MonoBehaviour
{
    public float currentValue = 1f;    // Здоровье
    public UnityEvent onDestroyObstacle;

    public void GetDamage(float value)
    {
        currentValue -= value;
        currentValue = Mathf.Clamp(currentValue, 0f, 1f);  // Ограничиваем диапазон от 0 до 1

        // Изменяем цвет объекта в зависимости от значения здоровья
        GetComponent<Renderer>().material.color = Color.Lerp(Color.white, Color.red, 1 - currentValue);

        if (currentValue <= 0)
        {
            onDestroyObstacle?.Invoke();
            Destroy(gameObject);
        }
    }
}
