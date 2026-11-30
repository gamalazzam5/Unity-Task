
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class movingObj : MonoBehaviour
{
    private Rigidbody2D reg;
    private Animator anim;
    public string isrun;
    public float speed = 14f;

    // Start is called before the first frame update
    void Start()
    {
        reg = GetComponent<Rigidbody2D>();
        anim = GetComponentInParent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        float x = 0;
        float y = reg.linearVelocity.y;   // keep gravity when not pressing up/down

        if (Input.GetKey("right"))
        {
            x = speed;
            transform.localScale = new Vector3(3, 3, 1);
            anim.SetBool(isrun, true);
        }
        else if (Input.GetKey("left"))
        {
            x = -speed;
            transform.localScale = new Vector3(-3, 3, 1);
            anim.SetBool(isrun, true);
        }
        else if (Input.GetKey("up"))
        {
            y = speed;
            anim.SetBool(isrun, false);
        }
        else if (Input.GetKey("down"))
        {
            y = -speed;
            anim.SetBool(isrun, false);
        }

        // التعديل: الرجوع إلى Idle عند ترك أزرار اليمين والشمال
        if (x == 0)
        {
            anim.SetBool(isrun, false);
        }

        reg.linearVelocity = new Vector2(x, y);
    }
}
