using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    public float speed = 3.0f;
    public float distance = 5.0f;
    public bool moveOnZAxis = false;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        float offset = Mathf.PingPong(Time.time * speed, distance) - (distance / 2f);

        if (moveOnZAxis)
        {
            transform.position = startPos + new Vector3(0, 0, offset);
        }
        else
        {
            transform.position = startPos + new Vector3(offset, 0, 0);
        }
    }
}
