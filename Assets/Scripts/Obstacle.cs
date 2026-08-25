using UnityEngine;
public class Obstacle : MonoBehaviour
{
    [SerializeField] private float minSize = 0.5f;
    [SerializeField] private float maxSize = 2f;
    Rigidbody2D rb;
    [SerializeField] private float minSpeed = 300f;
    [SerializeField] private float maxSpeed = 450f;
    [SerializeField] private float maxSpinSpeed = 10f;
    private void Start()
    {
        // -----random size-----//
        float randomSize = Random.Range(minSize, maxSize);
        transform.localScale = new Vector3(randomSize, randomSize, 1);
        // -----random tốc độ-----//
        float randomSpeed = Random.Range(minSpeed, maxSpeed) / randomSize;
        Debug.Log("randomSpeed"
            + randomSpeed);
        Vector2 randomDirection = Random.insideUnitCircle;
        //-----tham chiếu đến Rigidbody của unity-----//
        rb = GetComponent<Rigidbody2D>();
        //-----đẩy GO với trọng lực tốc độ và hướng hình tròn random-----//
        rb.AddForce(randomDirection * randomSpeed);
        //-----tạo 1 lực random xoay hình xoắn ốc-----//
        float randomToque = Random.Range(-maxSpinSpeed, maxSpinSpeed);
        rb.AddTorque(randomToque);
    }
    private void Update()
    {

    }
}
