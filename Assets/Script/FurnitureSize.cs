using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;

public class FurnitureSize : MonoBehaviourPun
{
    [SerializeField] private InputField widthInput;
    [SerializeField] private InputField heightInput;

    private Transform target;

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;

        if (target != null)
        {
            Vector3 scale = target.localScale;
            if (widthInput != null) widthInput.text = (scale.x * 100f).ToString();
            if (heightInput != null) heightInput.text = (scale.z * 100f).ToString();
        }
    }

    public void OnWidthChanged(string value)
    {
        if (!photonView.IsMine || target == null || string.IsNullOrEmpty(value)) return;

        if (float.TryParse(value, out float cm))
        {
            Vector3 scale = target.localScale;
            scale.x = cm / 100f;
            target.localScale = scale;
            photonView.RPC("SyncScale", RpcTarget.Others, scale);
        }
    }

    public void OnHeightChanged(string value)
    {
        if (!photonView.IsMine || target == null || string.IsNullOrEmpty(value)) return;

        if (float.TryParse(value, out float cm))
        {
            Vector3 scale = target.localScale;
            scale.z = cm / 100f;
            target.localScale = scale;
            photonView.RPC("SyncScale", RpcTarget.Others, scale);
        }
    }

    [PunRPC]
    private void SyncScale(Vector3 newScale)
    {
        if (target != null)
        {
            target.localScale = newScale;

            if (widthInput != null) widthInput.text = (newScale.x * 100f).ToString();
            if (heightInput != null) heightInput.text = (newScale.z * 100f).ToString();
        }
    }
}
