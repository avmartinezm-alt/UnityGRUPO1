using UnityEngine;

public class EfectoMovimiento : MonoBehaviour
{
    public float bobSpeed = 8f;
    public float bobAmount = 0.05f;

    private float defaultY;
    private float timer;

    void Start()
    {
        defaultY = transform.localPosition.y;
    }

    void Update()
    {
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        bool moving = horizontal != 0 || vertical != 0;

        if (moving)
        {
            timer += Time.deltaTime * bobSpeed;

            Vector3 pos = transform.localPosition;
            pos.y = defaultY + Mathf.Sin(timer) * bobAmount;
            transform.localPosition = pos;
        }
        else
        {
            timer = 0;

            Vector3 pos = transform.localPosition;
            pos.y = Mathf.Lerp(pos.y, defaultY, Time.deltaTime * 5);
            transform.localPosition = pos;
        }
    }
}
