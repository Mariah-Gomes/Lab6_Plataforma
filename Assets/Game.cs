using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Game : MonoBehaviour
{
    public static Game I;
    public int lives = 3, score = 0, collected = 0, requiredThisLevel = 0;

    void Awake(){ if(I){ Destroy(gameObject); return; } I=this; DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += (_,__) => { collected = 0; CountCollectiblesInScene(); };
    }

    public void AddScore(int v){ score += v; }
    public void TakeHit(int v=1){ lives -= v; if(lives<=0) SceneManager.LoadScene("GameOver"); }
    public void GotItem(int v=1){ collected += v; if(collected>=requiredThisLevel) SceneManager.LoadScene("Victory"); }

    void CountCollectiblesInScene(){
        requiredThisLevel = GameObject.FindGameObjectsWithTag("Collectible").Length;
    }
}

