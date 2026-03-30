using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField]
    private float _speed = 5f;
    [SerializeField]
    private float _mouseSensitivity = 2f;
    [SerializeField]
    private Transform _cameraRoot;
    [SerializeField]
    private float _interactDistance = 2f;
    [SerializeField]
    private LayerMask _artifactLayer;
    [SerializeField]
    private ToolController _toolController;

    private CharacterController _controller;

    private float _verticalRotation = 0f;

    private void Start()
    {
        _controller = GetComponent<CharacterController>();

        if (!GetComponent<PlayerNetwork>().IsMine)
        {
            GetComponentInChildren<Camera>().gameObject.SetActive(false);
            enabled = false;
        }
    }

    private void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 move = transform.right * x + transform.forward * z;
        _controller.Move(move * _speed * Time.deltaTime);

        float mouseX = Input.GetAxis("Mouse X") * _mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * _mouseSensitivity;

        transform.Rotate(Vector3.up * mouseX);
        _verticalRotation -= mouseY;
        _verticalRotation = Mathf.Clamp(_verticalRotation, -90f, 90f);
        _cameraRoot.localRotation = Quaternion.Euler(_verticalRotation, 0f, 0f);

        Debug.DrawLine(_toolController.transform.position, _toolController.transform.position + _toolController.transform.up * _interactDistance, Color.cyan, 1f);
        if (_toolController.IsActive && Input.GetKeyDown(KeyCode.E))
        {
            TryInteract();
        }
    }

    private void TryInteract()
    {
        Ray ray = new Ray(
            _toolController.transform.position,
            _toolController.transform.up
        );

        if (Physics.Raycast(ray, out RaycastHit hit, _interactDistance, _artifactLayer))
        {
            Artifact artifact = hit.collider.GetComponent<Artifact>();

            if (artifact != null && artifact.CanCollect)
            {
                artifact.TryCollect(this);
            }
        }
    }
}