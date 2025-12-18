using UnityEngine;

public class PlayerController : MonoBehaviour
{
    const float LANE_X = 37f;
    int currentLane = 1; // 0=ç∂ 1=íÜâõ 2=âE

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A)) Move(-1);
        if (Input.GetKeyDown(KeyCode.D)) Move(1);
    }

    void Move(int dir)
    {
        currentLane = Mathf.Clamp(currentLane + dir, 0, 2);
        float x = (currentLane - 1) * LANE_X;
        transform.position = new Vector3(x, transform.position.y, transform.position.z);
    }
}
