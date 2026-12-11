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

        databaseManager.AñadirUsuarioBaseDeDatos(nombreUsuario, constraseña);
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
