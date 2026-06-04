using UnityEngine;
using Photon.Pun;

public class FurnitureParentSync : MonoBehaviourPun
{
    // 바닥을 부모로 설정하는 RPC
    [PunRPC]
    public void RPC_SetParent(int floorViewID)
    {
        // ViewID를 이용해 해당 PhotonView를 찾음
        PhotonView floorView = PhotonView.Find(floorViewID);

        // 해당 오브젝트가 존재하고, Transform을 가져올 수 있으면
        if (floorView != null)
        {
            // 부모 설정
            transform.SetParent(floorView.transform);
        }
    }
}