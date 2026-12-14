using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement; // este using es para cambiar de escena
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

	[SerializeField] CambiarEscenaManager cambiarEscenaManager;
	[SerializeField] GameObject panelErrorLogin;
	[SerializeField] GameObject panelErrorRegister;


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
			InfoPlayer.Instance.SetNombreUsuario(nombreUsuario); // guardamos en nombre de usuario
			cambiarEscenaManager.CambiarEscena("EscenaPostRegistro"); // entramos a la escena de despues del login 
		}
        else
        {
			panelErrorLogin.SetActive(true); // activamos el panel de error
			panelErrorRegister.SetActive(false);
			Debug.Log("Usuario o contraseña incorrectos");
        }
    }

    public void Register()
    {
        nombreUsuario = inputUsuario.text;
        constraseña = inputContraseña.text;

        if (databaseManager.AñadirUsuarioBaseDeDatos(nombreUsuario, constraseña) == true){ // añadimos el usuario, si se añade, muestra que se ha realizado y cambia de escena
			Debug.Log("Usuario registrado correctamente");
			InfoPlayer.Instance.SetNombreUsuario(nombreUsuario); // guardamos en nombre de usuario

			cambiarEscenaManager.CambiarEscena("EscenaPostRegistro"); // entramos a la escena de despues del login 
		}
		else
		{
			panelErrorRegister.SetActive(true); // activamos el panel de error
			panelErrorLogin.SetActive(false);
			Debug.Log("Este usuario ya existe");
		}
	}

    public void Logout()
    {
        
    }
}
