using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Buttons : MonoBehaviour
{
    public void Multijugador()
    {
        SceneManager.LoadScene("Multiplayer");
    }
    public void Salir()
    {
        Application.Quit();
    }
}
