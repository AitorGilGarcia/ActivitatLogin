using Mono.Data.Sqlite;
using System.Data;
using UnityEngine;

public class DatabaseManager : MonoBehaviour
{

    string password;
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
        string dbAitor = "URI=file:" + Application.dataPath + "/MyDataBase.sqlite"; //creamos la base de datos sobre el fichero MyDataBase
        IDbConnection dbConnection = new SqliteConnection(dbAitor); // ahora creamos la conexión de la base de datos
        dbConnection.Open(); // abrimos la base de datos


        IDbCommand dbCommandCreateTable = dbConnection.CreateCommand(); // creamos la variable dbCommandCeateTable para hacer un comando para crear una tabla TEXT UNIQUE NOT NULL, CHECK(length(psw) >= 8  )
        dbCommandCreateTable.CommandText = "CREATE TABLE IF NOT EXISTS tablaUsuariosRegistrados " + // hacemos el comando para crear la tabla que va a tener la infomación de los usuarios
            "(id INTEGER PRIMARY KEY, nombreUsuario TEXT UNIQUE NOT NULL, contraseña TEXT CHECK(length(" + password + ") >= 8)  )";

        dbCommandCreateTable.ExecuteReader(); // hacemos que ejecute la comanda
        return dbConnection;
    }
}
