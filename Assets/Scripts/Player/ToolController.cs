using Photon.Pun;
using UnityEngine;

public class ToolController : MonoBehaviourPun
{
    [SerializeField] private Renderer _renderer;
    [SerializeField] private Material _commonMaterial;
    [SerializeField] private Material _activeMaterial;

    public bool IsActive { get; private set; }

    private void Start()
    {
        photonView.RPC(nameof(SetIsActive), RpcTarget.AllBuffered, false);
    }

    private void Update()
    {
        if (!photonView.IsMine) return;

        if (Input.GetMouseButtonDown(0))
        {
            Toggle();
        }
    }

    private void Toggle()
    {
        IsActive = !IsActive;
        photonView.RPC(nameof(SetIsActive), RpcTarget.AllBuffered, IsActive);
    }

    [PunRPC]
    private void SetIsActive(bool isActive)
    {
        IsActive = isActive;
        _renderer.material = isActive ? _activeMaterial : _commonMaterial;
    }
}