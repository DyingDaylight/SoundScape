using UnityEngine;

public class CameraController : MonoBehaviour
{
    public GameObject soundtrack1;
    public GameObject soundtrack2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SwitchToLevel(int i)
    {
        if (i == 1)
        {
            GetComponent<Animator>().SetTrigger("ToLeft");
            soundtrack1.GetComponent<AudioSource>().Play();
            soundtrack2.GetComponent<AudioSource>().Stop();
        } 
        else if (i == 2)
        {
            GetComponent<Animator>().SetTrigger("ToRight");
            soundtrack2.GetComponent<AudioSource>().Play();
            soundtrack1.GetComponent<AudioSource>().Stop();
        }
        else
        {
            Debug.Log("Invalid values of the level");
        }
    }
}
