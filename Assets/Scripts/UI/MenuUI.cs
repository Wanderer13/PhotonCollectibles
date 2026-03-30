using UnityEngine;

public class MenuUI : MonoBehaviour
{
    public void OnConnectClick()
    {
        GameManager.Instance.SetState(GameManager.GameState.Connecting);
    }
}