using UnityEngine;
using System.Collections;

public class CambiarModos : MonoBehaviour
{
    public ModoAutomatico SModoAuto;
    public bool flag2;
    public GameObject botonAuto;
    public GameObject botonManual;
    public GameObject botonRojo;
    public GameObject botonAmarillo;
    public GameObject botonVerde;
    public void CambiarManual()
    {
        Debug.Log("Ay dios mio");
        SModoAuto.CambiarRojo();
        Debug.Log("Ay dios mio cambioa rojo");
        botonManual.SetActive(false);
        botonAmarillo.SetActive(true);
        botonAuto.SetActive(false);
        SModoAuto.DetenerCorrutinas();
        flag2 = false;
    }
    public void CambiarAuto()
    {
        if (flag2 == false)
        {
            SModoAuto.CambiarRojo();
            SModoAuto.flag = false;
            botonManual.SetActive(false);
            botonAuto.SetActive(true);
            botonRojo.SetActive(false);
            botonAmarillo.SetActive(false);
            botonVerde.SetActive(false);
            flag2 = true;
        }
    }
}
