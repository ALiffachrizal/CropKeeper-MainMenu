using UnityEngine;
using UnityEngine.SceneManagement; 

public class MainMenuManager : MonoBehaviour
{
    [Header("Panel UI")]
    public GameObject panelKesulitan; 

    // 1. Tombol Start sekarang fungsinya membuka Panel Kesulitan, bukan langsung main
    public void BukaMenuKesulitan()
    {
        panelKesulitan.SetActive(true);
    }

    // 2. Tombol Easy (Mulai dengan 1 Ayam)
    public void PilihEasy()
    {
        PlayerPrefs.SetInt("LevelKesulitan", 1); 
        SceneManager.LoadScene("GameScene"); 
    }

    // 3. Tombol Medium (Mulai dengan 2 Ayam)
    public void PilihMedium()
    {
        PlayerPrefs.SetInt("LevelKesulitan", 2); 
        SceneManager.LoadScene("GameScene"); 
    }

    // 4. Tombol Hard (Mulai dengan 3 Ayam)
    public void PilihHard()
    {
        PlayerPrefs.SetInt("LevelKesulitan", 3); 
        SceneManager.LoadScene("GameScene"); 
    }


    public void ExitGame()
    {
        Debug.Log("Keluar dari Game!");
        Application.Quit(); 
    }
}