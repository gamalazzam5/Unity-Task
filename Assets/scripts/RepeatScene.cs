using UnityEngine;

public class RepeatScene : MonoBehaviour
{
    public GameObject bgA;
    public GameObject bgB;
    public GameObject groupA;      // first section, already in the scene
    public GameObject groupB;      // prefab
    public GameObject rightWall;
    public GameObject door;
    public int count = 3;          // sections added after the first one: B, A, B, ...

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        float widthA = GetWidth(bgA);
        float widthB = GetWidth(bgB);

        float offset = 0;
        float lastWidth = widthA;

        for (int i = 1; i <= count; i++)
        {
            bool useB = i % 2 == 1;
            GameObject group = useB ? groupB : groupA;
            float width = useB ? widthB : widthA;

            // distance between the centers of two sections
            offset += (lastWidth + width) / 2;
            lastWidth = width;

            Vector3 place = groupA.transform.position + Vector3.right * offset;
            Instantiate(group, place, Quaternion.identity);
        }

        // distance from the end of the first section to the end of the last one
        float shift = offset + (lastWidth - widthA) / 2;

        rightWall.transform.position += Vector3.right * shift;
        door.transform.position += Vector3.right * shift;
        door.SetActive(true);
    }

    // works for scene objects and for objects inside a prefab
    float GetWidth(GameObject bg)
    {
        return bg.GetComponent<SpriteRenderer>().sprite.bounds.size.x * bg.transform.lossyScale.x;
    }
}
