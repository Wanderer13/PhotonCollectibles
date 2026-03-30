using Photon.Pun;
using UnityEngine;

public class RoomManager : MonoBehaviour
{
    public static RoomManager Instance;

    [SerializeField] private Transform[] _spawnPoints;
    [SerializeField] private GameObject _playerPrefab;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        SpawnPlayer();
    }

    public void SpawnPlayer()
    {
        Transform spawn = _spawnPoints[Random.Range(0, _spawnPoints.Length)];

        PhotonNetwork.Instantiate(
            _playerPrefab.name,
            spawn.position,
            spawn.rotation
        );
    }
}