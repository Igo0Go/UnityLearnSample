using UnityEngine;

public class InteractiveBox : MonoBehaviour
{
    private InteractiveBox next;

    public void AddNext(InteractiveBox box)
    {
        next = box;
    }

    private void Update()
    {
        if (next != null)
        {
            Debug.DrawLine(transform.position, next.transform.position, Color.green);

            RaycastHit hit;
            Vector3 direction = next.transform.position - transform.position;

            // Проверяем попадание луча в объект
            if (Physics.Raycast(transform.position, direction, out hit))
            {
                ObstacleItem obstacle = hit.collider.GetComponent<ObstacleItem>();
                if (obstacle != null)
                {
                    obstacle.GetDamage(Time.deltaTime);
                }
            }
        }
    }
}
