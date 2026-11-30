using UnityEngine;

public class cameraFollow : MonoBehaviour
{
    public GameObject player;
    public BoxCollider2D leftWall;
    public BoxCollider2D rightWall;
    public float smoothSpeed = 5f;
    public float wallMargin = 6f;   // how far the camera can see past a wall

    private Camera cam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = GetComponent<Camera>();
        transform.position = new Vector3(GetTargetX(), transform.position.y, transform.position.z);
    }

    // LateUpdate runs after the player has moved
    void LateUpdate()
    {
        float x = Mathf.Lerp(transform.position.x, GetTargetX(), smoothSpeed * Time.deltaTime);
        transform.position = new Vector3(x, transform.position.y, transform.position.z);
    }

    float GetTargetX()
    {
        float halfWidth = cam.orthographicSize * cam.aspect;
        float minX = leftWall.bounds.center.x - wallMargin + halfWidth;
        float maxX = rightWall.bounds.center.x + wallMargin - halfWidth;
        return Mathf.Clamp(player.transform.position.x, minX, maxX);
    }
}
