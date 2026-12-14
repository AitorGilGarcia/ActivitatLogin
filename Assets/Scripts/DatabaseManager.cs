using Mono.Data.Sqlite;
using System.Data;
using System.Data.Common;
using UnityEngine;

public class DatabaseManager : MonoBehaviour
{

    private IDbConnection dbConnection;// creamos la variable que va a llamar al metodo CreateAndOpenDataBase(), 

    private void Awake()
    {
        dbConnection = CreateAndOpenDataBase();

    }

    private void OnDestroy()
    {
        dbConnection.Close(); // al destruirse (cuando cambio de escena) se cierra :).
        dbConnection.Dispose(); // esto libera recursos que esta relacionado con la base de datos
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public IDbConnection CreateAndOpenDataBase() // la hacemos de tipo IDbConnection para poder devolver la conexion de la base de datos
    {
        string dbUri = "URI=file:" + Application.dataPath + "/BaseDeDatosAitor.sqlite"; // creamos la base de datos sobre el fichero .sqlite
        IDbConnection dbConnection = new SqliteConnection(dbUri); // ahora creamos la conexión de la base de datos
        dbConnection.Open(); // abrimos la base de datos


        IDbCommand dbCommandCreateTable = dbConnection.CreateCommand(); // creamos la variable dbCommandCeateTable para hacer un comando para crear una tabla TEXT UNIQUE NOT NULL, CHECK(length(psw) >= 8  )
        dbCommandCreateTable.CommandText = "CREATE TABLE IF NOT EXISTS tablaUsuariosRegistrados " + // hacemos el comando para crear la tabla que va a tener la infomación de los usuarios
            "(id INTEGER PRIMARY KEY AUTOINCREMENT, nombreUsuario TEXT UNIQUE NOT NULL, contraseña TEXT CHECK(length(contraseña) >= 8)  )"; // el autoincrement es para que se vaya sumando segun los usuarios que hay
        dbCommandCreateTable.ExecuteNonQuery(); // esto hace que ejecute la comanda
        //dbCommandCreateTable.ExecuteReader(); // hacemos que ejecute la comanda
        return dbConnection;
    }

    public bool AñadirUsuarioBaseDeDatos(string nombreUsuario, string contraseña)
    {
		if (contraseña.Length < 8) // compruebo de primeras si la contraseña es valida, esto es mas para errores y el popup que no otra cosa, porque se comprueba con el Check
		{
			return false;
		}

		bool añadirUsuario = true; // bool para poder ver si se ha añadido

        if (ExisteUsuario(nombreUsuario) == true) // compruba si existe, si existe, paa este metodo
        {
			// Debug.Log("Este usuario ya existe");
			añadirUsuario = false;

		}

        if (añadirUsuario == true){

			IDbCommand dbCommandInsertValues = dbConnection.CreateCommand(); // creamos la variable dbCommandInsertValues para que tenga el comando del isnert
			dbCommandInsertValues.CommandText = "INSERT INTO tablaUsuariosRegistrados (nombreUsuario,contraseña) " +
				"VALUES (@nombre, @contraseña)"; // creamos la comanda para añadir el usuario y la contraseña

			dbCommandInsertValues.Parameters.Add(new SqliteParameter("@nombre", nombreUsuario));
			dbCommandInsertValues.Parameters.Add(new SqliteParameter("@contraseña", contraseña));

			dbCommandInsertValues.ExecuteNonQuery(); // esto hace que ejecute la comanda

			// Debug.Log("Usuario registrado correctamente");
		}


		return añadirUsuario;

	}

    public bool LoginUsuarioBaseDeDatos(string nombreUsuario, string contraseña)
    {
        
        IDbCommand dbCommandReadValues = dbConnection.CreateCommand();
        dbCommandReadValues.CommandText = "SELECT nombreUsuario, contraseña FROM tablaUsuariosRegistrados WHERE nombreUsuario = @nombre AND contraseña = @contraseña"; // comprueba que tiene el n

        dbCommandReadValues.Parameters.Add(new SqliteParameter("@nombre", nombreUsuario));
        dbCommandReadValues.Parameters.Add(new SqliteParameter("@contraseña", contraseña));


        IDataReader reader = dbCommandReadValues.ExecuteReader();

        bool loginCorrecto = reader.Read(); // vemos si el login se ha completado o no,
                                            // va a devolver false si no encuentra el usuario y la contraseña correcta o si no existe, true si coincide

        reader.Close(); // paramos la lectura

        return loginCorrecto; 
    }

    public bool ExisteUsuario(string nombreUsuario)
    {
        IDbCommand dbCommandReadValues = dbConnection.CreateCommand(); // creamos la variable que contiene el comando
        dbCommandReadValues.CommandText = "SELECT nombreUsuario FROM tablaUsuariosRegistrados WHERE nombreUsuario = @nombre"; // comando para comprobar si existe el usuario que ha introducido

        dbCommandReadValues.Parameters.Add(new SqliteParameter("@nombre", nombreUsuario)); // crea el identificador @nombre que es igual al nombre que ha introducido

        IDataReader reader = dbCommandReadValues.ExecuteReader(); // hacemos el reader para que se ejecute el comando para leer

        bool existe = reader.Read(); // si lee, es true, osea que existe el usuario, si no, no existe :)

        reader.Close(); // paramos la lectura

        return existe;

    }

}
