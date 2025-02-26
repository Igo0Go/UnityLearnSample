using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShrinkAndDestroyChildrenScript : SampleScript
{
    private Transform target;
    public float shrinkDuration = 1.0f;
    private void Awake()
    {
        target = transform;
    }

    [ContextMenu("Use")]
    public override void Use()
    {
        if (target != null)
        {
            StartCoroutine(ShrinkAndDestroyChildren());
        }
        else
        {
            Debug.LogWarning("Что-то пошло не так!");
        }
    }

    private IEnumerator ShrinkAndDestroyChildren()
    {
        Dictionary<Transform, Vector3> initialScales = new Dictionary<Transform, Vector3>();

        foreach (Transform child in target)
        {
            initialScales[child] = child.localScale;
        }

        float elapsedTime = 0f;
        while (elapsedTime < shrinkDuration)
        {
            elapsedTime += Time.deltaTime;
            float scale = Mathf.Lerp(1f, 0f, elapsedTime / shrinkDuration);

            foreach (Transform child in initialScales.Keys)
            {
                child.localScale = initialScales[child] * scale;
            }

            yield return null;
        }

        foreach (Transform child in initialScales.Keys)
        {
            Destroy(child.gameObject);
        }
    }

}
