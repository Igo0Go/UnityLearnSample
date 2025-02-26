using System.Collections;
using UnityEngine;

public class RotateScript : SampleScript
{
    public Vector3 endAngle = Vector3.zero;
    public float speed = 10;

    [ContextMenu("go")]

    public override void Use()
    {
        StartCoroutine(RotationCoroutine());
    }

    private IEnumerator RotationCoroutine()
    {
        Quaternion startRotation = transform.rotation;
        Quaternion endRotation = startRotation * Quaternion.Euler(endAngle);
        float t = 0;

        while (t <= 1)
        {
            t += (Time.deltaTime * speed) / Quaternion.Angle(startRotation, endRotation);
            transform.rotation = Quaternion.Lerp(startRotation, endRotation, t);
            yield return null;
        }
        //if (t >= 1)
        //{
        //    transform.rotation = endRotation; 
        //}
    }
}

//using UnityEngine;

//public class RotateScript : SampleScript
//{
//    public float rotationSpeed = 10f;
//    public Vector3 targetRotation = new Vector3(0, 90, 0);

//    private bool isRotating = false;
//    private Quaternion startRotation;
//    private Quaternion endRotation;
//    private float rotationProgress = 0f;

//    [ContextMenu("go")]
//    public override void Use()
//    {
//        if (!isRotating)
//        {
//            isRotating = true;
//            startRotation = transform.rotation;
//            endRotation = startRotation * Quaternion.Euler(targetRotation);
//            rotationProgress = 0f;
//        }
//    }


//    private void Update()
//    {
//        if (isRotating)
//        {
//            rotationProgress += (rotationSpeed * Time.deltaTime) / Quaternion.Angle(startRotation, endRotation);
//            print("-" + rotationProgress);
//            //rotationProgress = Mathf.Clamp01(rotationProgress);
//            //print("+" + rotationProgress);

//            transform.rotation = Quaternion.Slerp(startRotation, endRotation, rotationProgress);

//            if (rotationProgress >= 1f)
//            {
//                isRotating = false;
//                transform.rotation = endRotation;
//            }
//        }
//    }
//}