using UnityEngine;
using Photon.Pun;

public class FurnitureSpawner : MonoBehaviour
{
    public float chairHeight = 0.6f;
    public float bedHeight = 0.6f;
    public float closetHeight = 0.6f;
    public float dresserHeight = 0.6f;
    public float fridgeHeight = 0.6f;
    public float sofaHeight = 0.6f;
    public float wallHeight = 0.6f; // 추가된 벽
    public float washingmachineHeight = 0.6f; // 세탁기 코드 추가

    public FurnitureUI furnitureUI; // UI 연동을 위한 참조

    // 공통된 가구 생성 로직을 하나의 함수로 묶음
    private void SpawnFurniture(string prefabName, float height)
    {
        GameObject floorObject = FindFloor(); // 바닥 오브젝트 찾기

        if (floorObject == null)
        {
            Debug.LogWarning("바닥이 아직 생성되지 않았습니다.");
            return;
        }

        Transform floorTransform = floorObject.transform;
        Vector3 upDirection = floorTransform.up;
        float floorHeight = floorTransform.localScale.y;

        float spawnDistance = (floorHeight / 2f) + (height / 2f);
        Vector3 spawnPosition = floorTransform.position + upDirection * spawnDistance;
        Quaternion spawnRotation = floorTransform.rotation;

        GameObject furniture = PhotonNetwork.Instantiate(prefabName, spawnPosition, spawnRotation);

        // 부모 동기화를 위한 RPC 호출
        PhotonView floorView = floorTransform.GetComponent<PhotonView>();
        PhotonView furnitureView = furniture.GetComponent<PhotonView>();

        if (floorView != null && furnitureView != null)
        {
            int floorID = floorView.ViewID;
            furnitureView.RPC("RPC_SetParent", RpcTarget.AllBuffered, floorID);
        }

        // UI 연동
        if (furnitureUI != null)
        {
            furnitureUI.SetTarget(furniture);
        }
    }

    // 각 가구별로 생성 버튼 연결용 함수
    public void SpawnChair() { SpawnFurniture("Chair", chairHeight); }
    public void SpawnBed() { SpawnFurniture("Bed", bedHeight); }
    public void SpawnCloset() { SpawnFurniture("Closet", closetHeight); }
    public void SpawnDresser() { SpawnFurniture("Dresser", dresserHeight); }
    public void SpawnFridge() { SpawnFurniture("Fridge", fridgeHeight); }
    public void SpawnSofa() { SpawnFurniture("Sofa", sofaHeight); }
    public void SpawnWall() { SpawnFurniture("Wall", wallHeight); } // 벽 추가
    public void SpawnWashingmachine() { SpawnFurniture("Washingmachine", washingmachineHeight); } // 세탁기 추가

    // 현재 씬에서 "Floor" 태그가 붙은 바닥 오브젝트를 찾아 반환
    private GameObject FindFloor()
    {
        GameObject[] allObjects = GameObject.FindGameObjectsWithTag("Floor");
        if (allObjects.Length > 0)
        {
            return allObjects[0];
        }
        return null;
    }
}