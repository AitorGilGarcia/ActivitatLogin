using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarEscenaManager : MonoBehaviour
{
	[SerializeField] string nombreEscena;

	
	public void CambiarEscenaBoton() // Para utilizarlo desde el Inspector del botón
	{
		SceneManager.LoadScene(nombreEscena);
	}

	
	public void CambiarEscena(string nombreEscena) // Para utilizarlo desde codigo
	{
		SceneManager.LoadScene(nombreEscena);
	}
}