using UnityEngine;

public class RandomWalker : MonoBehaviour
{
    public float speed = 2f;
    private Vector3 targetPosition;

    void Start()
    {
        transform.position = new Vector3(
        Random.Range(-10f, 10f),
        Random.Range(-10f, 10f),
        0
        );

        PickNewTarget();
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            PickNewTarget();
        }
    }

    void PickNewTarget()
    {
        float x = Random.Range(-10f, 10f); 
        float y = Random.Range(-5f, 5f);
        targetPosition = new Vector3(x, y, 0f);
    }
}
