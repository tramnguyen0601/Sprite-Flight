using UnityEditor.Search;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float thrustForce = 1f;
    Rigidbody2D rb;
    [SerializeField] private float maxSpeed = 5f;
    [SerializeField] private UIDocument uIDocument;
    [SerializeField] private Label scoreLabel;
    private float currentScore = 0f;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        scoreLabel = uIDocument.rootVisualElement.Q<Label>("scoreLabel");
    }
    private void Update()
    {
        AddScore();
        if (Mouse.current.leftButton.isPressed)
        {
            //ghi lại vị trí chuột bằng Vector3 & chuyển đổi vị trí chuột sang không gian thế giới trò chơi
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.value);
            //Xoay player đến vị trí chuột
            Vector2 direction = (mousePos - transform.position).normalized;
            transform.up = direction;
            //Debug.Log("Mouse Pos" + mousePos);
            rb.AddForce(direction * thrustForce);
            if (rb.linearVelocity.magnitude < maxSpeed)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
            }
        }
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        Destroy(gameObject);
    }

    private void AddScore()
    {
        currentScore = currentScore + Time.deltaTime;
        scoreLabel.text = "Score: " + Mathf.FloorToInt(currentScore * 10f).ToString();
    }
}
