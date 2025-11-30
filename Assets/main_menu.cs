using UnityEngine;
using UnityEngine.SceneManagement;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public void playGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex+1);
    }

    public void mainMenu() 
    {
        SceneManager.LoadScene("main_menu");
    }
    public void quitGame()
    {
        Application.Quit();
    }


    
}
