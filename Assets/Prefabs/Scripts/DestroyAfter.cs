using UnityEngine;
public class DestroyAfter : MonoBehaviour
{
    [SerializeField] private float destroyX = -15f;
    void Update()
    {
        if (transform.position.x < destroyX)
        {
            Destroy(gameObject);
        }
    }
}