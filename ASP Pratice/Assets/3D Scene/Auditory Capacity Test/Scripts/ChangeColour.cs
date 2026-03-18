using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
public class ChangeColour : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Material red;
    public Material green;
    public Material blue;

    public Material White;

    float timer;

    bool timerRunning = false;
    // Update is called once per frame
    void Update()
    {
        //Q = red
        //W = Green 
        //E = Blue
          if (Keyboard.current.qKey.wasPressedThisFrame) {
            GetComponent<MeshRenderer>().material = red;
            StartTimer();
        }

         if (Keyboard.current.wKey.wasPressedThisFrame) {
            GetComponent<MeshRenderer>().material = green;
            StartTimer();
        }

         if (Keyboard.current.eKey.wasPressedThisFrame) {
            GetComponent<MeshRenderer>().material = blue;
            StartTimer();
        }
    } 

    private void StartTimer()
{
    if (!timerRunning)
    {
        StartCoroutine(ChangeBack());
    }
    else
    {
        Debug.Log(timer);
        timer = 0.1f; // Reset countdown
    }
}

IEnumerator ChangeBack()
{
    timerRunning = true;
    timer = 0.1f;
    while (timer < 5f)
    {
        timer += Time.deltaTime;
        Debug.Log(timer);
        yield return null;
    }
    GetComponent<MeshRenderer>().material = White;
    timer = 0;
    timerRunning = false;
}
    
}
