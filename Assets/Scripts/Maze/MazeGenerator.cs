using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MazeGenerator : MonoBehaviour
{
    [HideInInspector]
    public int mazeWidth = 0, mazeHeight = 0;  // Dimension of the maze
    private int startX, startY;   // The Position our algorithm will start from

    MazeCell[,] maze;  // An Array of Maze cell Representing the maze grid

    Vector2Int currentCell;     // the Maze cell we are currently looking at

    Vector2Int endPoint;

    Stack<Vector2Int> pathStack = new Stack<Vector2Int>();


    public Vector2Int GetMazeDimensions()
    {
        mazeWidth = GameManager.Instance.SetGameDifficulty().x;
        mazeHeight = GameManager.Instance.SetGameDifficulty().y;
        return new Vector2Int(mazeWidth, mazeHeight);
    }

    public MazeCell[,] GetMaze()
    {

        GetMazeDimensions();

        maze = new MazeCell[mazeWidth, mazeHeight];

        for (int x = 0; x < mazeWidth; x++)
        {
            for (int y = 0; y < mazeHeight; y++)
            {
                maze[x, y] = new MazeCell(x, y);
            }
        }

        // Set ending point to the top-right corner
        endPoint = new Vector2Int(mazeWidth - 1, mazeHeight - 1);
        maze[endPoint.x, endPoint.y].visited = false;  // Mark the end point as not visited

        //start carving our maze path
        CarvePaths();

        return maze;
    }

    public Vector2Int GetEndPoint()
    {
        return endPoint;
    }


    public List<Direction> directions = new List<Direction>
    {
        Direction.UP, Direction.DOWN, Direction.LEFT, Direction.RIGHT,
    };



    List<Direction> GetValidDirections(Vector2Int cell)
    {
        List<Direction> validDirections = new List<Direction>();

        if (IsCellValid(cell.x, cell.y + 1)) validDirections.Add(Direction.UP);
        if (IsCellValid(cell.x, cell.y - 1)) validDirections.Add(Direction.DOWN);
        if (IsCellValid(cell.x + 1, cell.y)) validDirections.Add(Direction.RIGHT);
        if (IsCellValid(cell.x - 1, cell.y)) validDirections.Add(Direction.LEFT);

        return validDirections;
    }

    public Vector2Int GetNextCell(Vector2Int cell, Direction direction)
    {
        switch (direction)
        {
            case Direction.UP:
                return new Vector2Int(cell.x, cell.y + 1);
            case Direction.DOWN:
                return new Vector2Int(cell.x, cell.y - 1);
            case Direction.RIGHT:
                return new Vector2Int(cell.x + 1, cell.y);
            case Direction.LEFT:
                return new Vector2Int(cell.x - 1, cell.y);
            default:
                return cell;
        }
    }   

    bool IsCellValid(int x, int y)
    {
        //if the cell is outside of the map or has already been visited, we consider it invalid
        return !(x < 0 || y < 0 || x >= mazeWidth || y >= mazeHeight || maze[x, y].visited);
    }


    void BreakWalls(Vector2Int primaryCell, Vector2Int secondaryCell)
    {
        if (primaryCell.x > secondaryCell.x)     //primary cell's Left wall
            maze[primaryCell.x, primaryCell.y].leftWall = false;
        else if (primaryCell.x < secondaryCell.x)    //secondary Cell's Left wall
            maze[secondaryCell.x, secondaryCell.y].leftWall = false;
        else if (primaryCell.y < secondaryCell.y)     //primary cell's top wall
            maze[primaryCell.x, primaryCell.y].topWall = false;
        else if (primaryCell.y > secondaryCell.y)    //secondary Cell's top wall
            maze[secondaryCell.x, secondaryCell.y].topWall = false;
    }

    void CarvePaths()
    {
        currentCell = new Vector2Int(startX, startY);
        pathStack.Push(currentCell);
        maze[currentCell.x, currentCell.y].visited = true;

        while (pathStack.Count > 0)
        {
            List<Direction> validDirections = GetValidDirections(currentCell);
            if (validDirections.Count > 0)
            {
                Direction randomDirection = validDirections[Random.Range(0, validDirections.Count)];
                Vector2Int nextCell = GetNextCell(currentCell, randomDirection);
                BreakWalls(currentCell, nextCell);
                currentCell = nextCell;
                pathStack.Push(currentCell);
                maze[currentCell.x, currentCell.y].visited = true;
            }
            else
            {
                currentCell = pathStack.Pop();
            }
        }
    }

}

public enum Direction
{
    UP,
    DOWN,
    LEFT,
    RIGHT
}


public class MazeCell
{
    public bool visited;
    public int x, y;
    public bool topWall;
    public bool leftWall;

    public MazeCell(int x, int y)
    {
        this.x = x;
        this.y = y;
        visited = false;
        topWall = leftWall = true;
    }
}

//void CarvePath(int x, int y)
//{
//    if (x < 0 || y < 0 || x > mazeWidth - 1 || y > mazeHeight - 1 || maze[x, y].visited)
//    {
//        x = y = 0;
//        Debug.LogWarning("Starting position is out of bounds, defaulting to 0, 0.");
//    }

//    currentCell = new Vector2Int(x, y);
//    List<Vector2Int> path = new List<Vector2Int>();

//    bool deadEnd = false;
//    while (!deadEnd)
//    {
//        Vector2Int nextCell = CheckNeighbours();

//        if (nextCell == currentCell)
//        {
//            for (int i = path.Count - 1; i >= 0; i--)
//            {
//                currentCell = path[i];
//                path.RemoveAt(i);
//                nextCell = CheckNeighbours();

//                if (nextCell != currentCell) break;
//            }

//            if (nextCell == currentCell)
//                deadEnd = true;
//        }
//        else
//        {
//            BreakWalls(currentCell, nextCell);
//            maze[currentCell.x, currentCell.y].visited = true;
//            currentCell = nextCell;
//            path.Add(currentCell);
//        }
//    }
//}


//Vector2Int CheckNeighbours()
//{
//    List<Direction> rndDir = GetRandomDirections();

//    foreach (Direction dir in rndDir)
//    {
//        Vector2Int neighbour = currentCell;

//        switch (dir)
//        {
//            case Direction.Up:
//                neighbour.y++;
//                break;
//            case Direction.Down:
//                neighbour.y--;
//                break;
//            case Direction.Right:
//                neighbour.x++;
//                break;
//            case Direction.Left:
//                neighbour.x--;
//                break;
//        }

//        if (IsCellValid(neighbour.x, neighbour.y))
//            return neighbour;
//    }

//    return currentCell;
//}
//List<Direction> GetRandomDirections()
//{
//    List<Direction> dir = new List<Direction>(directions);
//    List<Direction> rndDir = new List<Direction>();

//    while (dir.Count > 0)
//    {
//        int rnd = Random.Range(0, dir.Count);
//        rndDir.Add(dir[rnd]);
//        dir.RemoveAt(rnd);
//    }

//    return rndDir;
//}
