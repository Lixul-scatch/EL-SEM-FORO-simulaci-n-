using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarEscena : MonoBehaviour
{
   //Función para ir a la escena de gameplay
    public void IrGameplay()
    {
       //Llamada para cambiar escena a la escena "Gameplay"
        SceneManager.LoadScene("Gameplay");
       //Mensaje por consola
        Debug.Log("He cambiado de escena");
    }
    public void IrMenu()
    {
        //Llamada para cambiar escena a la escena "Menu"
        SceneManager.LoadScene("Menu");
        //Mensaje por consola
        Debug.Log("He cambiado de escena");
    }
}
