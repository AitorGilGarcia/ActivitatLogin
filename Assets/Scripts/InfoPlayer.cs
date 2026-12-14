using UnityEngine;

public class InfoPlayer : MonoBehaviour
{
	public static InfoPlayer Instance;

	private string nombreUsuario;

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
			DontDestroyOnLoad(gameObject);
		}
		else
		{
			Destroy(gameObject);
		}
	}

	public string GetNombreUsuario(){ // Get para pillar en nombre

		return nombreUsuario;

	}

	public void SetNombreUsuario(string NewnombreUsuario){ // set para cambiar el nombre

		nombreUsuario = NewnombreUsuario;

	}
	

}