using System.Collections;
using UnityEngine;
public class CameraYMove : MonoBehaviour
{
    [SerializeField] private float offsetY = -3f;
    [SerializeField] private float duration = 1f; 
    [SerializeField] private float targetY;
    private IEnumerator MoveRoutine()
    {

        float startY = transform.position.y;
        float startX = transform.position.x;
        float startZ = transform.position.z;

        // 1. önce hedefin biraz altýna git
        Vector3 startPos = transform.position;
        Vector3 belowTarget = new Vector3(startX, targetY + offsetY, startZ);
        float t = 0f;
        // AÞAÐI HAREKET
        while (t < 1f)
        {
            t += Time.deltaTime / (duration * 0.5f);
            float y = Mathf.Lerp(startPos.y, belowTarget.y, t);
            transform.position = new Vector3(startX, y, startZ);
            yield return null;
        }
        // 2. yukarý hedefe smooth çýk
        t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / (duration * 0.5f);
            float y = Mathf.Lerp(belowTarget.y, targetY, t);
            transform.position = new Vector3(startX, y, startZ);
            yield return null;
        }
    }
    private void PlayerController_StartPlayer()
    {
        StartCoroutine(MoveRoutine());
    }
    private void OnEnable()
    {
        MenuButtons.StartGame += PlayerController_StartPlayer;
    }
    private void OnDisable()
    {
        MenuButtons.StartGame -= PlayerController_StartPlayer;
    }
}