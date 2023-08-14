using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindowDeleter : MonoBehaviour
{

    public float waitTime;

    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("Initializing...");
        StartCoroutine(WaitForTime());
    }

    IEnumerator WaitForTime()
    {
        Debug.Log("Please wait " + waitTime + " second(s)");
        yield return new WaitForSeconds(waitTime);
        Destroy(this.gameObject);
        yield return null;
    }
}
