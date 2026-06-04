using UnityEngine;                          // Unity 엔진 관련 기능들을 사용하기 위해 선언
using UnityEngine.EventSystems;             // 마우스 이벤트 인터페이스(드래그 등)를 사용하기 위해 선언
using Photon.Pun;                           // Photon 네트워크 기능을 사용하기 위해 선언 (Pun = Photon Unity Networking)

// 이 스크립트는 가구를 마우스로 드래그할 수 있게 만들어주는 스크립트입니다.
// PhotonView를 통해 네트워크로 동기화되며, 다른 사람이 만든 것도 움직일 수 있습니다.
public class DraggableFurniture : MonoBehaviourPun, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private Vector3 offset;                 // 마우스와 오브젝트 중심 사이 거리 저장
    private Camera cam;                     // 메인 카메라를 저장할 변수
    private bool isDragging;                // 현재 드래그 중인지 여부를 나타냅니다

    private Vector3 originalPosition;       // 드래그 시작 전에 오브젝트가 있던 위치를 저장합니다

    void Start()
    {
        cam = Camera.main;                 // 시작할 때 메인 카메라를 찾습니다
    }

    // 드래그가 시작될 때 호출되는 함수입니다
    public void OnBeginDrag(PointerEventData eventData)
    {
        // 내가 만든 오브젝트가 아니더라도, 드래그를 위해 소유권을 요청합니다
        if (!photonView.IsMine)
        {
            photonView.RequestOwnership(); // Photon 서버에 소유권을 요청합니다 (내가 조작할 수 있게 됨)
        }

        // 현재 오브젝트의 위치를 저장해둡니다 (겹쳤을 때 되돌리기 위해)
        originalPosition = transform.position;

        // 마우스의 화면 좌표를 월드 좌표로 변환해서 오프셋을 계산합니다
        Vector3 worldPoint = cam.ScreenToWorldPoint(
            new Vector3(Input.mousePosition.x, Input.mousePosition.y, cam.WorldToScreenPoint(transform.position).z)
        );

        offset = transform.position - worldPoint; // 마우스 클릭한 지점과 오브젝트 중심 사이 거리 계산
        isDragging = true;                        // 드래그 상태를 true로 설정
    }

    // 드래그 중일 때마다 호출되는 함수입니다 (마우스를 움직이는 동안 계속 실행됨)
    public void OnDrag(PointerEventData eventData)
    {
        // 현재 드래그 상태가 아니거나, PhotonView의 소유자가 아니면 실행하지 않습니다
        if (!isDragging || !photonView.IsMine) return;

        // 바닥 오브젝트를 찾습니다 (태그가 "Floor"인 오브젝트를 씬에서 검색)
        GameObject floorObject = GameObject.FindGameObjectWithTag("Floor");

        // 바닥 오브젝트가 존재할 때만 아래 로직 실행
        if (floorObject != null)
        {
            // 바닥의 Transform 컴포넌트를 가져옵니다 (위치, 회전, 스케일 등 사용하기 위해)
            Transform floorTransform = floorObject.transform;

            // 바닥의 '위쪽 방향 벡터'를 가져옵니다 (회전이 적용된 위쪽 방향)
            Vector3 floorUp = floorTransform.up;

            // 바닥의 중심 위치를 가져옵니다
            Vector3 floorCenter = floorTransform.position;

            // 바닥 윗면의 중앙 위치를 계산합니다 (높이 절반만큼 위쪽으로 이동)
            Vector3 floorTop = floorCenter + floorUp * (floorTransform.localScale.y / 2f);

            // 바닥 평면을 정의합니다 (위쪽 방향과 윗면 위치를 기반으로 평면 생성)
            Plane floorPlane = new Plane(floorUp, floorTop);

            // 현재 마우스 위치를 기준으로 광선을 생성합니다 (화면 → 3D 공간으로 변환)
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            // 생성한 광선이 바닥 평면과 만나는 지점을 계산합니다
            if (floorPlane.Raycast(ray, out float enter))
            {
                // 교차 지점의 실제 3D 좌표를 가져옵니다
                Vector3 hitPoint = ray.GetPoint(enter);

                // 해당 지점을 살짝 위로 띄웁니다 (바닥과 겹치지 않게 0.01m 위로)
                Vector3 targetPosition = hitPoint + floorUp * 0.01f;

                // 계산된 위치로 오브젝트를 이동시킵니다
                transform.position = targetPosition;
            }
        }
    }


    // 드래그가 끝났을 때 호출되는 함수입니다
    public void OnEndDrag(PointerEventData eventData)
    {
        isDragging = false; // 드래그 종료 상태로 설정

        // 현재 위치에서 겹치는 오브젝트가 있는지 확인합니다
        Collider[] overlaps = Physics.OverlapBox(
            transform.position,                    // 중심 좌표
            transform.localScale * 0.49f,          // 크기 (오브젝트의 절반보다 살짝 작게 설정하여 자기 자신 제외)
            transform.rotation                     // 회전 포함한 박스 설정
        );

        foreach (Collider col in overlaps) // 충돌된 모든 콜라이더를 검사합니다
        {
            // 자기 자신이 아니고, 태그가 Furniture인 다른 가구와 겹쳤다면
            if (col.gameObject != this.gameObject && col.gameObject.CompareTag("Furniture"))
            {
                transform.position = originalPosition; // 원래 위치로 되돌리기
                return; // 함수 종료
            }
        }
    }
}
