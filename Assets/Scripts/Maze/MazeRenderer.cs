using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MazeRenderer : MonoBehaviour
{
    [SerializeField] MazeGenerator mazeGenerator;
    [SerializeField] GameObject mazeCellPrefab;
    [SerializeField] GameObject exitPrefab;

    //this is the physical size of our maze cell, Getting this wrong will result in maze Overlapping or visible gap b/w each cells
    public float cellSize = 2f;

    // Start is called before the first frame update
    void Update()
    {
        //Get our MazeGenerator Script to make us a Maze.
        if (GameManager.Instance.isGameOver == false && GameManager.Instance.isMazeGenerated == false)
        {
            //CLEAR ANY CHILDREN BEFORE RENDERING
            ClearChildren(transform);


            MazeCell[,] maze = mazeGenerator.GetMaze();


            Vector2Int endPoint = mazeGenerator.GetEndPoint();
            // Instantiate an exit object at the ending point
            GameObject exit = Instantiate(exitPrefab, new Vector3((float)endPoint.x * cellSize, 0f, (float)endPoint.y * cellSize), Quaternion.identity);

            //Loop through every cell in the maze
            for (int x = 0; x < mazeGenerator.mazeWidth; x++)
            {
                for (int y = 0; y < mazeGenerator.mazeHeight; y++)
                {
                    //Instantiate a new maze cell prefab as a child of the mazeRenderer Object.
                    GameObject newCell = Instantiate(mazeCellPrefab, new Vector3((float)x * cellSize, 0f, (float)y * cellSize), Quaternion.identity, transform);

                    //get a reference to the Cell's MazeCell Prefab Script.
                    MazeCellObject mazeCell = newCell.GetComponent<MazeCellObject>();

                    //determine which walls need to be active
                    bool top = maze[x, y].topWall;
                    bool left = maze[x, y].leftWall;

                    //bottom and right walls are deactivate by default unless We are at the bottom or right or edge of the maze
                    bool right = false;
                    bool bottom = false;

                    if (x == mazeGenerator.mazeWidth - 1)
                        right = true;
                    if (y == 0)
                        bottom = true;

                    mazeCell.Init(top, bottom, right, left);
                }
            }
            GameManager.Instance.isMazeGenerated = true;
        }
    }

    private void ClearChildren(Transform gameObject)
    {
        foreach (Transform child in gameObject)
        {
            Destroy(child.gameObject);
        }
    }

}
