using UnityEngine;
using Photon.Pun;

public class FurnitureClick : MonoBehaviourPun
{
    private FurnitureUI uiScript;

    void Start()
    {
        GameObject uiObj = GameObject.Find("FurnitureUI");
        if (uiObj != null)
        {
            uiScript = uiObj.GetComponent<FurnitureUI>();
        }
    }

    void OnMouseDown()
    {
        PhotonView view = GetComponent<PhotonView>();
        if (view != null)
        {
            // 1. 아직 내가 주인이 아니라면 소유권 요청
            if (!view.IsMine)
            {
                view.RequestOwnership();
            }

            // 2. UI 연결
            if (uiScript != null)
            {
                uiScript.SetTarget(gameObject);
            }
        }
    }
}
