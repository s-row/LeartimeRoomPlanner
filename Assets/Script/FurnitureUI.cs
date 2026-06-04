using UnityEngine;
using UnityEngine.UI;
using Photon.Pun; // Photon을 사용하기 위해 추가

public class FurnitureUI : MonoBehaviourPunCallbacks
{
    public GameObject targetFurniture; // 선택된 가구

    public Button deleteButton;
    public Button rotateButton;
    public InputField widthInput;
    public InputField heightInput;

    private bool isRotating = false;
    private float rotateInterval = 0.2f;
    private float rotateTimer = 0f;
    private Vector3 originalScale;

    void Start()
    {
        if (deleteButton != null)
            deleteButton.onClick.AddListener(OnDeleteButtonClicked);

        if (rotateButton != null)
        {
            EventTriggerListener trigger = EventTriggerListener.Get(rotateButton.gameObject);
            if (trigger != null)
            {
                trigger.onPointerDown += StartRotate;
                trigger.onPointerUp += StopRotate;
            }
        }

        if (widthInput != null)
            widthInput.onEndEdit.AddListener(delegate { OnScaleChanged(); });

        if (heightInput != null)
            heightInput.onEndEdit.AddListener(delegate { OnScaleChanged(); });
    }


    void Update()
    {
        if (isRotating && targetFurniture != null && targetFurniture.transform != null)
        {
            rotateTimer += Time.deltaTime;
            if (rotateTimer >= rotateInterval)
            {
                // 다시 한 번 방어적 체크
                if (targetFurniture == null || targetFurniture.transform == null)
                {
                    isRotating = false;
                    return;
                }

                targetFurniture.transform.Rotate(Vector3.up, 30f);
                rotateTimer = 0f;

                // 실시간 회전 동기화
                if (PhotonNetwork.IsMasterClient)
                {
                    photonView.RPC("SyncRotation", RpcTarget.AllBuffered, targetFurniture.transform.rotation);
                }
            }
        }
    }

    public void OnDeleteButtonClicked()
    {
        if (targetFurniture != null)
        {
            PhotonView view = targetFurniture.GetComponent<PhotonView>();
            if (view != null && view.IsMine)
            {
                PhotonNetwork.Destroy(targetFurniture); // 실시간 삭제
            }
            else
            {
                // 소유권을 먼저 요청한 다음 삭제할 수 있도록 처리
                view.RequestOwnership(); // 소유권 먼저 요청
                PhotonNetwork.Destroy(targetFurniture);
            }

            targetFurniture = null;
        }

    }

    public void StartRotate(GameObject go)
    {
        isRotating = true;
        rotateTimer = rotateInterval;
    }

    public void StopRotate(GameObject go)
    {
        isRotating = false;
    }

    // 크기 조절에 사용
    public void SetTarget(GameObject furniture)
    {
        targetFurniture = furniture;
        GetComponent<FurnitureSize>()?.SetTarget(furniture.transform);

        // FurnitureInfo에서 원본 스케일 받아오기
        FurnitureInfo info = furniture.GetComponent<FurnitureInfo>();
        if (info != null)
        {
            originalScale = info.originalScale;
        }
        else
        {
            // 없으면 현재 스케일을 그냥 기준으로 사용
            originalScale = furniture.transform.localScale;
        }

        Vector3 currentScale = furniture.transform.localScale;

        // 원본이 0이면 나누기 에러 방지용
        float widthRatio = (originalScale.x != 0f) ? currentScale.x / originalScale.x : 1f;
        float heightRatio = (originalScale.y != 0f) ? currentScale.y / originalScale.y : 1f;

        widthInput.text = widthRatio.ToString("F2");
        heightInput.text = heightRatio.ToString("F2");
    }

    public void OnScaleChanged()
    {
        //null 검사 추가: targetFurniture가 없으면 실행 안 함
        if (targetFurniture == null) return;

        float width, height;

        //잘못된 입력 무시
        if (!float.TryParse(widthInput.text, out width)) return;
        if (!float.TryParse(heightInput.text, out height)) return;

        //scale을 입력 값 기반으로 다시 계산
        Vector3 newScale = new Vector3(originalScale.x * width, originalScale.y * height, originalScale.z * width);

        targetFurniture.transform.localScale = newScale;

        //Photon 동기화가 필요한 경우
        PhotonView view = targetFurniture.GetComponent<PhotonView>();
        if (view != null && view.IsMine)
        {
            photonView.RPC("SyncScale", RpcTarget.OthersBuffered, newScale);
        }
    }

    // RPC: 삭제 동기화
    [PunRPC]
    private void SyncDelete()
    {
        if (targetFurniture != null)
        {
            Destroy(targetFurniture);
            targetFurniture = null;
        }
    }

    // RPC: 회전 동기화
    [PunRPC]
    private void SyncRotation(Quaternion rotation)
    {
        if (targetFurniture != null)
        {
            targetFurniture.transform.rotation = rotation;
        }
    }

    // RPC: 크기 동기화
    [PunRPC]
    private void SyncScale(Vector3 newScale)
    {
        if (targetFurniture != null)
        {
            targetFurniture.transform.localScale = newScale;
        }
    }
}