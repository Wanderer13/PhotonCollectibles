using Photon.Pun;

public class Artifact : MonoBehaviourPun
{
    private bool _isCollected;

    public bool CanCollect => !_isCollected;

    public void TryCollect(PlayerController playerController)
    {
        PlayerNetwork playerNetwork = playerController.GetComponent<PlayerNetwork>();
        if (_isCollected || playerNetwork == null || !playerNetwork.IsMine) return;

        photonView.RPC(nameof(Collect), RpcTarget.MasterClient);
    }

    [PunRPC]
    private void Collect()
    {
        if (!PhotonNetwork.IsMasterClient || _isCollected) return;

        _isCollected = true;

        ArtifactManager.Instance.AddCollected();

        photonView.RPC(nameof(Hide), RpcTarget.AllBuffered);
    }

    [PunRPC]
    private void Hide()
    {
        gameObject.SetActive(false);
    }
}