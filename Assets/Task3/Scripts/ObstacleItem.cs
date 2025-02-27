using UnityEngine;
using UnityEngine.Events;

public class ObstacleItem : MonoBehaviour
{
    public float currentValue = 1f;    // Здоровье
    public UnityEvent onDestroyObstacle; // Событие уничтожения

    public void GetDamage(float value)
    {
        // Логика будет добавлена позже
    }
}
