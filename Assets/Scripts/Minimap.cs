using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Minimap : MonoBehaviour
{
    private float maxSize;   // Max Size of the maze

    [SerializeField] MazeGenerator mazeGenerator;
    [SerializeField] GameObject miniMap;
    [SerializeField] float zoomSpeed = 5f;
    [SerializeField] float minZoom = 1.0f;
    [SerializeField] float maxZoom;
    [SerializeField] float panSpeed = 10f;
    [SerializeField] float minX;  // Set your minimum X-coordinate limit
    [SerializeField] float maxX;   // Set your maximum X-coordinate limit
    [SerializeField] float minZ;  // Set your minimum Z-coordinate limit
    [SerializeField] float maxZ;   // Set your maximum Z-coordinate limit

    Vector3 camPosition;

    private Vector3 lastMousePosition;
    private Camera minimapCamera;

    private bool isMPressed;

    // Start is called before the first frame update
    void Start()
    {
        minimapCamera = GetComponent<Camera>();
        miniMap.SetActive(false);
        isMPressed = false;

    }

    void Update()
    {
        if (GameManager.Instance.isMazeGenerated == false)
        {
            HandleCameraPos();
            maxZoom = maxSize;
        }
        HandleZoom();
        if (minimapCamera.orthographicSize < maxZoom)  // Check if zoomed in before allowing drag
        {
            HandleDrag();
        }
        HandleReset();
        HandleMapControl();
    }

    void HandleCameraPos()
    {
        // Assuming mazeWidth and mazeHeight are the dimensions of your maze
        maxSize = Mathf.Max(mazeGenerator.GetMazeDimensions().x, mazeGenerator.GetMazeDimensions().y);
        minimapCamera.orthographicSize = maxSize + 1;
        // Assuming mazeWidth and mazeHeight are the dimensions of your maze
        camPosition = new Vector3(mazeGenerator.GetMazeDimensions().x - 1, 10, mazeGenerator.GetMazeDimensions().y - 1);
        minimapCamera.transform.position = camPosition;
        minX = camPosition.x - maxSize;
        maxX = camPosition.x + maxSize;
        minZ = camPosition.z - maxSize;
        maxZ = camPosition.z + maxSize;
    }

    void HandleZoom()
    {
        float scrollWheelInput = Input.GetAxis("Mouse ScrollWheel");
        minimapCamera.orthographicSize = Mathf.Clamp(minimapCamera.orthographicSize - scrollWheelInput * zoomSpeed, minZoom, maxZoom);
    }

    void HandleDrag()
    {
        if (Input.GetMouseButtonDown(0))
        {
            lastMousePosition = Input.mousePosition;
        }

        if (Input.GetMouseButton(0))
        {
            Vector3 deltaMouse = Input.mousePosition - lastMousePosition;

            // Calculate the movement vector based on the mouse drag
            Vector3 moveVector = new Vector3(-deltaMouse.x, 0f, -deltaMouse.y) * panSpeed * Time.deltaTime;

            // Calculate the new position after the move
            Vector3 newPosition = transform.position + moveVector;

            // Clamp the new position within the specified limits
            newPosition.x = Mathf.Clamp(newPosition.x, minX, maxX);
            newPosition.z = Mathf.Clamp(newPosition.z, minZ, maxZ);

            // Move the camera to the clamped position
            transform.position = newPosition;

            lastMousePosition = Input.mousePosition;
        }
    }

    void HandleReset()
    {
        if (Input.GetMouseButtonDown(1))
        {
            HandleCameraPos();
        }
    }

    void HandleMapControl()
    {
        if (Input.GetKeyDown(KeyCode.M) && !isMPressed)
        {
            GameManager.Instance.isMapActive = true;
            StartCoroutine(MapShowingRoutine());

        }
    }

    IEnumerator MapShowingRoutine()
    {
        miniMap.SetActive(true);
        yield return new WaitForSeconds(10.0f);
        GameManager.Instance.isMapActive = false;
        miniMap.SetActive(false);
        transform.gameObject.SetActive(false);
        isMPressed = true;
    }

}
