using UnityEngine;

public class CoinSpin : MonoBehaviour
{

    public float spinSpeed = 90f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       transform.Rotate(0,0,spinSpeed*Time.deltaTime);
    }
}
