using Fusion;
using Fusion.Sockets;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PhotonManager : MonoBehaviour, INetworkRunnerCallbacks
{
    [SerializeField] private NetworkRunner runner; // Referencia al NetworkRunner, es el cerebro del online, es quien manda y recibe datos
    [SerializeField] private NetworkSceneManagerDefault sceneManager; // Referencia al NetworkSceneManagerDefault, es quien maneja las escenas en el online
    [SerializeField] private NetworkPrefabRef prefabPlayer; // referencia al player prefab

    private Dictionary<PlayerRef, NetworkObject> playerList = new Dictionary<PlayerRef, NetworkObject>(); // Diccionario para guardar los objetos de los jugadores
  
    public void OnConnectedToServer(NetworkRunner runner) // Cuando se conecta al servidor
    {

    }

    public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason) //Cuando la conexion falla

    {

    }

    public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token) // Cuando se recibe una solicitud de conexion
    {

    }

    public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data) // Cuando se recibe una respuesta de autenticacion personalizada
    {

    }

    public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason) // Cuando se desconecta del servidor
    {

    }

    public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken) // Cuando se migra el host
    {

    }

    public void OnInput(NetworkRunner runner, NetworkInput input) // Cuando se recibe una entrada
    {
        NetworkInfoData data = new NetworkInfoData()
        {
            move = InputManager.Instance.GetMoveInput(), // Obtenemos la posicion del jugador
            rotation = InputManager.Instance.GetMouseDelta(), // Obtenemos la rotacion del jugador
        };

        if (InputManager.Instance.WasRunInputPressed())
        {
            data.buttons.Set(NetworkInfoData.BUTTON_RUN, true);
        }

        if (InputManager.Instance.ShootInputPressed())
        {
            data.buttons.Set(NetworkInfoData.BUTTON_FIRE, true);
        }

        if (InputManager.Instance.ReloadInputPressed())
        {
            data.buttons.Set(NetworkInfoData.BUTTON_RELOAD, true);
        }

        if (InputManager.Instance.InteractInputPressed())
        {
            data.buttons.Set(NetworkInfoData.BUTTON_INTERACT, true);
        }

        input.Set(data);

    }

    public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input) // Cuando falta una entrada
    {

    }

    public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) // Cuando un objeto entra en el area de interes
    {

    }

    public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player) // Cuando un objeto sale del area de interes
    {

    }

    public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
    {
        if (!runner.IsServer) return; // Solo el servidor puede spawnear jugadores


        if (SceneManager.GetActiveScene().name == "Scene")  // Si estamos en la escena Shooter
            Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (!playerList.ContainsKey(player)) // Si el jugador no esta en la lista
        {
            Debug.Log($"Player Joined: {player.PlayerId}");
            Vector3 spawnPosition = new Vector3(0f, 0f, -15f);
            NetworkObject networkObject = runner.Spawn(prefabPlayer, spawnPosition, Quaternion.identity, player);
            playerList.Add(player, networkObject);
            Debug.Log("Jugador unido : " + playerList.Count);
        }
        else
        {
            Debug.LogWarning($"Player {player.PlayerId} already exists in playerList.");
        }
    }
    public void OnPlayerLeft(NetworkRunner runner, PlayerRef player) // Cuando un jugador se va
    {

    }

    public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress) // Cuando se recibe el progreso de datos confiables
    {

    }

    public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ArraySegment<byte> data) // Cuando se recibe datos confiables
    {

    }

    public void OnSceneLoadDone(NetworkRunner runner) // Cuando se carga una escena
    {
        //// Si somos el servidor, intentamos hacer spawn del jugador
        //if (runner.IsServer)
        //{
        //    foreach (var player in runner.ActivePlayers)
        //    {
        //        if (!playerList.ContainsKey(player))
        //        {
        //            Vector3 spawnPosition = new Vector3(4f, 0f, -15f);
        //            NetworkObject networkObject = runner.Spawn(prefabPlayer, spawnPosition, Quaternion.identity, player);
        //            playerList.Add(player, networkObject);
        //        }
        //    }
        //}
    }

    public void OnSceneLoadStart(NetworkRunner runner) // Cuando se empieza a cargar una escena
    {

    }

    public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList) // Cuando se actualiza la lista de sesiones
    {

    }

    public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason) // Cuando se apaga el servidor
    {

    }

    public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message) // Cuando se recibe un mensaje de simulacion de usuario
    {

    }

    private void Update()
    {

    }

    private async void StartGame(GameMode game) // Metodo para iniciar el juego en modo host o cliente
    {
        runner.AddCallbacks(this); // Le decimos al runner que use este script para los callbacks

        runner.ProvideInput = true; // Le decimos al runner que reciba input

        var scene = SceneRef.FromIndex(SceneManager.GetActiveScene().buildIndex); // Referencia a la escena, que quieres cargar

        var sceneInfo = new NetworkSceneInfo(); // Info de la escena

        if (scene.IsValid)
        {
            sceneInfo.AddSceneRef(scene, LoadSceneMode.Additive); // Agregamos la escena de forma aditiva 
        }

        await runner.StartGame(new StartGameArgs // Iniciamos el juego
        {
            GameMode = game, // Modo de juego
            SessionName = "MiPartida", // Nombre de la sala
            Scene = sceneInfo, // Info de la escena
            PlayerCount = 10, // Numero maximo de jugadores
            CustomLobbyName = "MiLobby", // Nombre del lobby
            SceneManager = sceneManager // Le decimos al runner que use nuestro scene manager
        });

        GameObject canvas = GameObject.FindGameObjectWithTag("Canvas");
        if (canvas != null) canvas.SetActive(false);
    }

    public void StartGameAsHost()
    {
        StartGame(GameMode.Host);
    }

    public void StartGameAsClient()
    {
        StartGame(GameMode.Client);
    }
}
