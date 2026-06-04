using UnityEngine;                 // Unity 엔진 기능 사용
using Photon.Pun;                  // Photon 네트워크 기능 사용

// 바닥을 마우스로 회전시키는 스크립트입니다
// PhotonView를 이용하여 네트워크 상에서도 회전 동기화가 되도록 합니다
public class FloorRotator : MonoBehaviourPun
{
    public float rotationSpeed = 100f;      // 회전 속도를 설정합니다

    private float rotationX = 0f;           // X축 회전값을 저장할 변수입니다
    private float rotationY = 0f;           // Y축 회전값을 저장할 변수입니다

    private bool isDraggingFloor = false;   // 현재 마우스가 바닥을 클릭 중인지 확인하는 변수

    private PhotonView photonView;          // 이 오브젝트의 PhotonView를 저장하는 변수

    void Start()
    {
        // PhotonView 컴포넌트를 가져옵니다
        photonView = GetComponent<PhotonView>();
    }

    void Update()
    {
        // 마우스 왼쪽 버튼을 눌렀을 때 실행됩니다
        if (Input.GetMouseButtonDown(0))
        {
            // 마우스 커서 아래 바닥이 있는지 확인합니다
            isDraggingFloor = IsPointerOverFloor();

            // 바닥을 클릭했는데 내가 소유자가 아니라면 소유권을 요청합니다
            if (isDraggingFloor && !photonView.IsMine)
            {
                photonView.RequestOwnership();  // 소유권 요청
            }
        }

        // 마우스 버튼을 누른 상태에서 바닥을 클릭 중이고 내가 소유자일 경우만 회전 처리
        if (Input.GetMouseButton(0) && isDraggingFloor && photonView.IsMine)
        {
            // 마우스 이동량을 가져옵니다
            float mouseX = Input.GetAxis("Mouse X");
            float mouseY = Input.GetAxis("Mouse Y");

            // 마우스 움직임에 따라 회전값 누적
            rotationX -= mouseY * rotationSpeed * Time.deltaTime;
            rotationY += mouseX * rotationSpeed * Time.deltaTime;

            // X축 회전은 -90도 ~ 90도 제한
            rotationX = Mathf.Clamp(rotationX, -90f, 90f);

            // Y축은 360도 순환
            rotationY = Mathf.Repeat(rotationY, 360f);

            // 회전 적용
            transform.rotation = Quaternion.Euler(rotationX, rotationY, 0);
        }

        // 마우스 버튼을 뗐을 때 드래그 종료
        if (Input.GetMouseButtonUp(0))
        {
            isDraggingFloor = false;
        }
    }

    // 마우스 아래에 있는 오브젝트가 바닥인지 확인하는 함수
    private bool IsPointerOverFloor()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition); // 마우스 위치에서 광선 쏨
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit)) // 광선이 무언가에 닿았다면
        {
            return hit.collider.CompareTag("Floor"); // 닿은 물체가 "Floor" 태그면 true
        }

        return false; // 아니면 false
    }
}
