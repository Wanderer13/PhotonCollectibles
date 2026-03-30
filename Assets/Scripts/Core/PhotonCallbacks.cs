using System;
using Photon.Pun;

public class PhotonCallbacks : MonoBehaviourPunCallbacks
{
    public static PhotonCallbacks Instance;

    public event Action ConnectedToMaster;
    public event Action JoinedRoom;
    public event Action LeftRoom;
    public event Action JoinRandomFailed;

    private void Awake()
    {
        Instance = this;
    }

    public override void OnConnectedToMaster()
    {
        ConnectedToMaster?.Invoke();
    }

    public override void OnJoinedRoom()
    {
        JoinedRoom?.Invoke();
    }

    public override void OnLeftRoom()
    {
        LeftRoom?.Invoke();
    }

    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        JoinRandomFailed?.Invoke();
    }
}