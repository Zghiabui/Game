using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player;
    public Vector3 offset;

    // SmoothDamp cần 3 biến số này để hoạt động mượt mà
    public float smoothTime = 0.3f; // Thời gian để camera đuổi kịp (0.3 giây)
    private Vector3 velocity = Vector3.zero; // Biến nháp để Unity tự tính toán tốc độ

    void Start()
    {
        // Tự động tính khoảng cách ban đầu nếu chưa điền
        if (player != null)
        {
            // Nếu bạn quên chưa điền offset tay, dòng này sẽ lấy khoảng cách hiện tại
            if (offset == Vector3.zero)
                offset = transform.position - player.position;
        }
    }

    void FixedUpdate()
    {
        if (player == null) return;

        // 1. Tính vị trí mục tiêu (Vẫn bám theo đuôi xe)
        Vector3 targetPosition = player.TransformPoint(offset);

        // 2. DI CHUYỂN: Thay Lerp bằng SmoothDamp (FIX LỖI GIẬT)
        // Hàm này sẽ tự động tính toán để camera lướt đi mượt mà, không bị hiệu ứng dây thun
        transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);

        // 3. XOAY: Làm mượt cả góc xoay (Tránh camera bị quay ngoắt khi xe rung lắc)
        var targetRotation = Quaternion.LookRotation(player.position - transform.position);
        // Slerp giúp xoay từ từ thay vì nhìn ngay lập tức
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 10f * Time.deltaTime);
    }
}
