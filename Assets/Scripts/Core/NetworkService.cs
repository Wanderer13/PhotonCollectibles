using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class NetworkService : MonoBehaviour
{
    public static NetworkService Instance;

    private void Awake()
    {
        Instance = this;
    }

    private void OnEnable()
    {
        PhotonCallbacks.Instance.ConnectedToMaster += OnConnected;
        PhotonCallbacks.Instance.JoinRandomFailed += OnJoinFailed;
    }

    private void OnDisable()
    {
        PhotonCallbacks.Instance.ConnectedToMaster -= OnConnected;
        PhotonCallbacks.Instance.JoinRandomFailed -= OnJoinFailed;
    }

    public void Connect()
    {
        PhotonNetwork.AutomaticallySyncScene = true;
        PhotonNetwork.ConnectUsingSettings();
    }

    private void OnConnected()
    {
        PhotonNetwork.JoinRandomRoom();
    }

    private void OnJoinFailed()
    {
        PhotonNetwork.CreateRoom(null, new RoomOptions { MaxPlayers = 4 });
    }
}