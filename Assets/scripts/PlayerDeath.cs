using System.Runtime.ConstrainedExecution;
using UnityEngine;
using UnityEngine.SceneManagement;
public class PlayerDeath : MonoBehaviour {
    bool dead=false;
    [SerializeField] AudioSource deathsound;
    private void OnCollisionEnter(Collision other) {
        if(other.gameObject.CompareTag("Enemy Body")){
            GetComponent<MeshRenderer>().enabled=false;
    GetComponent<Rigidbody>().isKinematic=true;
     GetComponent<PlayerMovement>().enabled=false;
Die();
   } 
    }
   
    void Update()
    {
        if (transform.position.y<-2f && !dead)
        {
              
            Die();
        }
    }
   
   void Die(){
  deathsound.Play();
   Invoke(nameof(ReloadLevel),1.3f);
   dead=true;
   
   }
   void ReloadLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

}
