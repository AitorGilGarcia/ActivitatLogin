using TMPro;
using UnityEngine;

public class MostrarInfoPlayer : MonoBehaviour
{
	[SerializeField] TMP_Text textoNombre;

	string NombreUsuario;
	void Start()
	{
		textoNombre.text = "Bienvenido de nuevo, " + InfoPlayer.Instance.GetNombreUsuario(); // cuando empieza pilla el nombre del usuario de InfoPlayer con el metodo get
	}
}