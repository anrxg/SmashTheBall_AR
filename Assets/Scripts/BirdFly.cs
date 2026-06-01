using UnityEngine;

public class BirdFly : MonoBehaviour
{
    public float areaSize = 5f;
    public float speed = 2f;

    private Vector3 target;

    void Start()
    {
        PickNewTarget();
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            speed * Time.deltaTime
        );

        if(Vector3.Distance(transform.position, target) < 0.2f)
        {
            PickNewTarget();
        }
    }

    void PickNewTarget()
    {
        target = new Vector3(
            Random.Range(-areaSize, areaSize),
            Random.Range(1f, 3f),
            Random.Range(-areaSize, areaSize)
        );
    }
}