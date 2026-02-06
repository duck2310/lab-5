using UnityEngine;

public class PlayerSurfaceTest : MonoBehaviour
{
    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        // Không làm gì cả
        // Chỉ để physics & SurfaceEffector2D tự xử lý
    }
}
