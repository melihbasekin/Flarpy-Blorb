using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class LogicScript : MonoBehaviour
{
    public Text scoreText;
    public int Playerscore;
    public GameObject gameoverScreen;
    public AudioSource sfx_point;
    [ContextMenu("Increase Score")]
    public void addScore(int scoreToAdd)
    {
        Playerscore =Playerscore + scoreToAdd;
        scoreText.text = Playerscore.ToString();
        sfx_point.Play();  
    }
    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void gameOver()
        {
            gameoverScreen.SetActive(true);
        }
}
