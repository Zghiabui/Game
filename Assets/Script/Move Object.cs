using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveObject : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float turnSpeed = 100f;
    private Rigidbody rb;

    // Biến lưu trữ tín hiệu tạm thời
    private float vInput;
    private float hInput;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update dùng để NHẬN TÍN HIỆU (Chạy theo frame màn hình -> Rất mượt)
    void Update()
    {
        // Lưu giá trị phím bấm vào biến tạm
        vInput = Input.GetAxis("Vertical");
        hInput = Input.GetAxis("Horizontal");
    }

    // FixedUpdate dùng để XỬ LÝ VẬT LÝ (Chạy theo nhịp vật lý -> Ổn định)
    void FixedUpdate()
    {
        // 1. Xử lý di chuyển (Sử dụng tín hiệu đã lưu ở Update)
        Vector3 moveDirection = transform.forward * vInput * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + moveDirection);

        // 2. Xử lý xoay
        // Chỉ xoay khi có tín hiệu để tránh rung lắc
        if (Mathf.Abs(vInput) > 0.1f || Mathf.Abs(hInput) > 0.1f)
        {
            float turn = hInput * turnSpeed * Time.fixedDeltaTime;
            Quaternion turnRotation = Quaternion.Euler(0f, turn, 0f);
            rb.MoveRotation(rb.rotation * turnRotation);
        }
    }
}