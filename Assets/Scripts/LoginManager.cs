using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class LoginManager : MonoBehaviour
{

    [SerializeField] Button loginButton;
    [SerializeField] Button RegisterButton;

    [Header("Inputs")]
    [SerializeField] InputField inputUsuario;
    [SerializeField] InputField inputContraseña;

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
    }

    public void Register()
    {
        nombreUsuario = inputUsuario.text;
        constraseña = inputContraseña.text;
    }

    public void Logout()
    {
        
    }
}
