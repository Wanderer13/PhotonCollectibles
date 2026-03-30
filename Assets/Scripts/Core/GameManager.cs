using UnityEngine;
using UnityEngine.SceneManagement;
using Photon.Pun;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public enum GameState
    {
        Menu,
        Connecting,
        Playing,
        Ending
    }

    public GameState State { get; private set; }

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        SetState(GameState.Menu);
    }

    private void OnEnable()
    {
        PhotonCallbacks.Instance.JoinedRoom += OnJoinedRoom;
        PhotonCallbacks.Instance.LeftRoom += OnLeftRoom;
    }

    private void OnDisable()
    {
        PhotonCallbacks.Instance.JoinedRoom -= OnJoinedRoom;
        PhotonCallbacks.Instance.LeftRoom -= OnLeftRoom;
    }

    public void SetState(GameState newState)
    {
        State = newState;

        switch (newState)
        {
            case GameState.Menu:
                break;

            case GameState.Connecting:
                NetworkService.Instance.Connect();
                break;

            case GameState.Playing:
                break;

            case GameState.Ending:
                ReturnToMenu();
                break;
        }
    }

    public void OnJoinedRoom()
    {
        LoadGameScene();
        SetState(GameState.Playing);
    }

    public void OnGameFinished()
    {
        SetState(GameState.Ending);
    }

    private void LoadGameScene()
    {
        PhotonNetwork.LoadLevel("Game");
    }

    private void ReturnToMenu()
    {
        if (PhotonNetwork.InRoom)
        {
            PhotonNetwork.LeaveRoom();
            PhotonNetwork.Disconnect();
        }
    }

    private void OnLeftRoom()
    {
        SceneManager.LoadScene("Menu");
        SetState(GameState.Menu);
    }
}