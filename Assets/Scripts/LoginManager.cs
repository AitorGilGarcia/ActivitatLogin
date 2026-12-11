using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class LoginManager : MonoBehaviour
{
    [Header("Botones")]
    [SerializeField] Button loginButton;
    [SerializeField] Button RegisterButton;

    [Header("Inputs")]
    [SerializeField] TMP_InputField inputUsuario;
    [SerializeField] TMP_InputField inputContraseña;

    [Header("DatabaseManager")]
    [SerializeField] DatabaseManager databaseManager;


    string nombreUsuario;
    string constraseña;

    

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Login()
    {
        nombreUsuario = inputUsuario.text;
        constraseña = inputContraseña.text;

        //databaseManager.AñadirUsuarioBaseDeDatos(nombreUsuario, constraseña);

        if (databaseManager.LoginUsuarioBaseDeDatos(nombreUsuario, constraseña) == true) // si se logea muestra con el debug que se ha hecho el ligon si no, muestra el error
        {
            Debug.Log("Login correcto");
        }
        else
        {
            Debug.Log("Usuario o contraseña incorrectos");
        }
    }

    public void Register()
    {
        nombreUsuario = inputUsuario.text;
        constraseña = inputContraseña.text;

        databaseManager.AñadirUsuarioBaseDeDatos(nombreUsuario, constraseña);
    }

    public void Logout()
    {
        
    }
}
