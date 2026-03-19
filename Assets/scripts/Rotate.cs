using UnityEngine;

public class Rotate : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] float speedx;
    [SerializeField] float speedy;
    [SerializeField] float speedz;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(360 * speedx * Time.deltaTime,360 * speedy * Time.deltaTime,360 * speedz * Time.deltaTime);
    }
}
