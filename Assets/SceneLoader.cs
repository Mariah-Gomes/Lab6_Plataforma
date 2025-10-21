using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void LoadGame() => SceneManager.LoadScene("Level1"); 
    public void LoadStart() => SceneManager.LoadScene("Start");
    public void LoadI() => SceneManager.LoadScene("Instruction");
    public void LoadVictory() => SceneManager.LoadScene("Victory");
    public void LoadGameOver() => SceneManager.LoadScene("GameOver");
    public void Quit() => Application.Quit();
}