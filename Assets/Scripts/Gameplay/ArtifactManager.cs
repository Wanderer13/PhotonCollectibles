using UnityEngine;
using Photon.Pun;
using ExitGames.Client.Photon;

public class ArtifactManager : MonoBehaviourPunCallbacks
{
    public static ArtifactManager Instance;

    [SerializeField] private Transform[] _spawnPoints;
    [SerializeField] private GameObject _artifactPrefab;

    private const string KEY_CURRENT = "ArtifactCurrent";
    private const string KEY_TOTAL = "ArtifactTotal";

    private int _current;
    private int _total;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (PhotonNetwork.IsMasterClient)
        {
            _total = SpawnArtifacts();

            Hashtable props = new Hashtable
            {
                { KEY_CURRENT, 0 },
                { KEY_TOTAL, _total },
            };

            PhotonNetwork.CurrentRoom.SetCustomProperties(props);
        }
        else
        {
            TryApplyRoomProperties(PhotonNetwork.CurrentRoom.CustomProperties);
        }
    }

    private int SpawnArtifacts()
    {
        _current = 0;
        _total = _spawnPoints.Length;

        foreach (Transform point in _spawnPoints)
        {
            PhotonNetwork.InstantiateRoomObject(
                _artifactPrefab.name,
                point.position,
                point.rotation
            );
        }

        return _total;
    }

    public void AddCollected()
    {
        if (!PhotonNetwork.IsMasterClient) return;

        int newValue = _current + 1;

        Hashtable props = new Hashtable
        {
            { KEY_CURRENT, newValue },
        };

        PhotonNetwork.CurrentRoom.SetCustomProperties(props);
    }

    public override void OnRoomPropertiesUpdate(Hashtable propertiesThatChanged)
    {
        TryApplyRoomProperties(propertiesThatChanged);
    }

    private void TryApplyRoomProperties(Hashtable props)
    {
        if (props.ContainsKey(KEY_CURRENT))
        {
            _current = (int)props[KEY_CURRENT];
        }

        if (props.ContainsKey(KEY_TOTAL))
        {
            _total = (int)props[KEY_TOTAL];
        }

        GameplayUI.Instance.UpdateScores(_current, _total);

        CheckFinishCondition();
    }

    private void CheckFinishCondition()
    {
        if (_total > 0 && _current >= _total)
        {
            FinishGame();
        }
    }

    private void FinishGame()
    {
        GameManager.Instance.OnGameFinished();
    }
}