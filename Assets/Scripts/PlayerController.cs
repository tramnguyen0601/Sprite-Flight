using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float thrustForce = 1f;
    Rigidbody2D rb;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    private void Update()
    {
        if (Mouse.current.leftButton.isPressed)
        {
            //ghi lại vị trí chuột bằng Vector3 & chuyển đổi vị trí chuột sang không gian thế giới trò chơi
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
            //Xoay player đến vị trí chuột
            Vector2 direction = (mousePos - transform.position).normalized;
            transform.up = direction;
            Debug.Log("Mouse Pos" + mousePos);
            rb.AddForce(direction * thrustForce);
        }
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        Destroy(gameObject);
    }
}
