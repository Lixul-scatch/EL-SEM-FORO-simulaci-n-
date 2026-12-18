using UnityEngine;

public class ControlaadorMenu : MonoBehaviour
{
    //Bloque de variable
    public GameObject Panel;
    public bool estaEncendido;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Apagar el panel
        Panel.SetActive(false);

    }
    //Función para encender o apagar el panel alternamente
    public void ControlPanel()
    { 
        //Condición,== es comparación
        if (estaEncendido == false)
        {
            //Acción, significa asignación
            estaEncendido = true;
            //Enciende el panel 
            Panel.SetActive(true);
            //Lanzo el mensaje
            Debug.Log("he abierto el menu");
        }
        else
        {
            //Acción, significa asignación
            estaEncendido = false;
            //Enciende el panel 
            Panel.SetActive(false);
            //Lanzo el mensaje
            Debug.Log("he cerrado el menu");
        }
    
    
    }

}