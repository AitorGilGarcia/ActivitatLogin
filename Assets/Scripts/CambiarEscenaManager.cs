using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarEscenaManager : MonoBehaviour
{
	public void CambiarEscena(string nombreEscena)
	{
		SceneManager.LoadScene(nombreEscena);
	}
}