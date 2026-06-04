using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;
using Photon.Realtime;  // OnJoinedRoom을 위해 필요

public class ChatManager : MonoBehaviourPunCallbacks
{
    public Transform chatContent;
    public GameObject chatTextPrefab;
    public InputField chatInputField;

    public override void OnJoinedRoom()
    {
        // 방에 들어온 후 고유 닉네임 설정
        PhotonNetwork.NickName = "Player" + PhotonNetwork.LocalPlayer.ActorNumber;

        // 입장 메시지 전송
        SendChatMessage(PhotonNetwork.NickName + " join.");
    }

    public void OnSendButtonClicked()
    {
        string message = chatInputField.text;
        if (!string.IsNullOrEmpty(message))
        {
            string finalMessage = PhotonNetwork.NickName + ": " + message;
            photonView.RPC("ReceiveMessage", RpcTarget.All, finalMessage);
            chatInputField.text = "";
        }
    }

    [PunRPC]
    public void ReceiveMessage(string message)
    {
        GameObject newText = Instantiate(chatTextPrefab, chatContent);
        newText.GetComponent<Text>().text = message;
    }

    private void SendChatMessage(string message)
    {
        photonView.RPC("ReceiveMessage", RpcTarget.All, message);
    }
}
