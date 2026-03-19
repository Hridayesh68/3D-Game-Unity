using UnityEngine;
using UnityEngine.SceneManagement;
public class EndMenu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   
 public void QuitGame()
    {
        Application.Quit();
    }
        public void StartGame()
 {
     
            SceneManager.LoadScene(0);
        
 }
    
}
