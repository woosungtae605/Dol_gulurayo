using UnityEngine;

public class StoneRotate : MonoBehaviour
{
    [SerializeField] private float rotateSpeed;
    private float radius;

    private void Start()
    {
        radius = transform.localScale.x; // 지름 알고가기
    }

    public void RotateBySpeed(float speed)
    {
        float value = - (speed / (radius * Mathf.PI)); // 돌리는거 반대로 돌리려고 -한거임
        transform.rotation *= Quaternion.Euler(0, 0, value * rotateSpeed * Time.deltaTime); 
    }
}
