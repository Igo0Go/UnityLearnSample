using UnityEngine;

public class InteractiveRaycast : MonoBehaviour
{
    public GameObject prefab;
    private InteractiveBox selectedBox = null;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            RaycastHit hit;
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.CompareTag("InteractivePlane"))
                {
                    Vector3 spawnPosition = hit.point + hit.normal * 0.5f;  // Сдвигаем по нормали для предотвращения проникновения в текстуру
                    Instantiate(prefab, spawnPosition, Quaternion.identity);
                }
                else if (hit.collider.GetComponent<InteractiveBox>() != null)
                {
                    InteractiveBox box = hit.collider.GetComponent<InteractiveBox>();

                    if (selectedBox == null)
                    {
                        selectedBox = box;
                    }
                    else
                    {
                        selectedBox.AddNext(box);
                        selectedBox = null;
                    }
                }
            }
        }
        else if (Input.GetMouseButtonDown(1))
        {
            RaycastHit hit;
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out hit))
            {
                InteractiveBox box = hit.collider.GetComponent<InteractiveBox>();
                if (box != null)
                {
                    Destroy(box.gameObject);
                }
            }
        }
    }
}