using UnityEngine;

public class Paralax_BackGround : MonoBehaviour
{
    private float length, startPosition;
    [SerializeField] private float paralaxFactor; 
    public GameObject cam;
    [SerializeField] private bool isThisOneObject;

    [Header("Smooth Settings")]
    [SerializeField] private float smoothing = 10f; 

    void Start()
    {
        startPosition = transform.position.x;
        length = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    void LateUpdate()
    {
        float distance = cam.transform.position.x * paralaxFactor;
        float targetX = startPosition + distance;

        Vector3 targetPos = new Vector3(targetX, transform.position.y, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, targetPos, smoothing * Time.deltaTime);

        if (!isThisOneObject)
        {
            float temp = cam.transform.position.x * (1 - paralaxFactor);

            if (temp > startPosition + length)
            {
                startPosition += length;
            }
            else if (temp < startPosition - length)
            {
                startPosition -= length;
            }
        }
    }
}