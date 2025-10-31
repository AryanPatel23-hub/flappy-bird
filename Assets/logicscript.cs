using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class logicscript : MonoBehaviour
{
    public int playerscore;
    public Text scoretext;
    public GameObject Game_Over_scene;

    [ContextMenu("Increase score")]
    public void addscore(int scoreToAdd)
    {
        playerscore += scoreToAdd;
        scoretext.text = playerscore.ToString();
    }

    public void Restartgame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void Gameover()
    {
        Game_Over_scene.SetActive(true);
    }
}
