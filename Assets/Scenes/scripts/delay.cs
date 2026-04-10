using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class delay : MonoBehaviour
{
    public float delaytime = 2.0f;
    // Start is called before the first frame update
    private void Update()
    {
        Invoke("des",delaytime);
    }
    void des()
    {
        Destroy(gameObject);
    }
}
