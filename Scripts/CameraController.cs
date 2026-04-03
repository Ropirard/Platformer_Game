using UnityEngine;

public class CameraController : MonoBehaviour
{
    private Transform player;

    private Vector3 tempPos;
    
    [SerializeField] private float minX, maxX;

    [SerializeField] private float minY, maxY;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        tempPos = transform.position;
        tempPos.x = player.position.x;
        tempPos.y = player.position.y;
        
        if(tempPos.x < minX) tempPos.x = minX;
        if(tempPos.x > maxX) tempPos.x = maxX;
        
        if (tempPos.y < minY) tempPos.y = minY;
        if(tempPos.y > maxY) tempPos.y = maxY;
        
        transform.position = tempPos;
    }
}
