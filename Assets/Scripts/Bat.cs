using UnityEngine;

public class Bat : MonoBehaviour
{
    public float swingAngle = 180f;     // Total swing
    public float swingDuration = 0.5f; // Time for swing

    private Quaternion startRotation;
    private Quaternion targetRotation;

    private bool isSwinging = false;
    private float timer = 0f;

    void Start()
    {
        startRotation = transform.localRotation;
    }

    void Update()
    {
        if (isSwinging)
        {
            timer += Time.deltaTime;

            float t = timer / swingDuration;

            transform.localRotation =
                Quaternion.Lerp(startRotation, targetRotation, t);

            if (t >= 1f)
            {
                isSwinging = false;
                timer = 0f;

                // Return to initial position
                transform.localRotation = startRotation;
            }
        }
    }

    public void StartSwing()
    {
        targetRotation =
            startRotation * Quaternion.Euler(swingAngle, 0, 0);

        isSwinging = true;
        timer = 0f;
    }
}