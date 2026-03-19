using UnityEngine;

public class PlatformMovement : MonoBehaviour
{
   [SerializeField] GameObject[] waypoints;
   int i=0;
   [SerializeField] float speed=1f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    void Update()

    {
        if (Vector3.Distance(transform.position,waypoints[i].transform.position)<0.3f)
        {
            i++;
            if (i>=waypoints.Length)
            {
            i=0; 
            }
        }
        transform.position=Vector3.MoveTowards(transform.position, waypoints[i].transform.position, speed * Time.deltaTime);

            }
}
