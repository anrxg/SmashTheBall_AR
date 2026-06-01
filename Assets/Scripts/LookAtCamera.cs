using UnityEngine;

public class LookAtCamera : MonoBehaviour
{
    public float rotateSpeed = 5f;

    void Update()
    {
        Vector3 targetPos = Camera.main.transform.position;
        targetPos.y = transform.position.y;

        Vector3 direction = targetPos - transform.position;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotateSpeed * Time.deltaTime
        );
    }
}
