using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class HUD : MonoBehaviour
{
    public TextMeshProUGUI vidas, score, itens;
    void Update(){
        vidas.text = "Vidas: " + Game.I.lives;
        score.text = "Score: " + Game.I.score;
        itens.text = $"Itens: {Game.I.collected}/{Game.I.requiredThisLevel}";
    }
}

