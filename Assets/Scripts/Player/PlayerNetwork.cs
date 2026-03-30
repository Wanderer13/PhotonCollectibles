using Photon.Pun;
using UnityEngine;

public class PlayerNetwork : MonoBehaviourPun, IPunObservable
{
    private Vector3 _networkPos;
    private Quaternion _networkRot;

    public bool IsMine => photonView.IsMine;

    private void Start()
    {
        if (IsMine)
        {
            PhotonNetwork.LocalPlayer.TagObject = gameObject;
        }
    }

    private void Update()
    {
        if (!IsMine)
        {
            transform.position = Vector3.Lerp(transform.position, _networkPos, Time.deltaTime * 10);
            transform.rotation = Quaternion.Lerp(transform.rotation, _networkRot, Time.deltaTime * 10);
        }
    }

    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if (stream.IsWriting)
        {
            stream.SendNext(transform.position);
            stream.SendNext(transform.rotation);
        }
        else
        {
            _networkPos = (Vector3)stream.ReceiveNext();
            _networkRot = (Quaternion)stream.ReceiveNext();
        }
    }
}