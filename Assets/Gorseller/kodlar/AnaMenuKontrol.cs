using UnityEngine;
using UnityEngine.SceneManagement; 

public class AnaMenuKontrol : MonoBehaviour
{
    
    public void BaslaButonu()
    {
        
        SceneManager.LoadScene("OyunSahnesi");
    }

    
    public void CikisButonu()
    {
        
        Application.Quit();
    }
}