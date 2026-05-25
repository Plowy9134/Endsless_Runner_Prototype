using UnityEngine;
public class GroundMover : MonoBehaviour
{
    public float moveSpeed = 5f;
    void Update()
    {
        transform.Translate(moveSpeed * Time.deltaTime * Vector2.left);
    }
}