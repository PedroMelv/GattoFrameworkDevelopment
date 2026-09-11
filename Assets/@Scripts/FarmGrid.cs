using System;
using UnityEngine;

public enum TileType
{
    Center,
    TopRightCorner,
    TopLeftCorner,
    BottomRightCorner,
    BottomLeftCorner,
    TopEdge,
    RightEdge,
    LeftEdge,
    BottomEdge
}

public class FarmGrid : MonoBehaviour
{
    [SerializeField] private Vector2 tileOffset;
    [SerializeField] private float tileSize = 1;

    [SerializeField] private Transform pointA, pointB;


    [SerializeField] private Color centerColor = Color.yellow;

    [SerializeField] private Color topRightCorner = Color.red;
    [SerializeField] private Color topLeftCorner = Color.red;

    [SerializeField] private Color bottomRightCorner = Color.red;
    [SerializeField] private Color bottomLeftCorner = Color.red;

    [SerializeField] private Color topEdge = Color.green;
    [SerializeField] private Color rightEdge = Color.green;
    [SerializeField] private Color leftEdge = Color.green;
    [SerializeField] private Color bottomEdge = Color.green;

    [Space]

    [SerializeField] private FarmTile tilePrefab;


    private void Start()
    {
        Vector3Int positionA = ToGridPosition(pointA.position);
        Vector3Int positionB = ToGridPosition(pointB.position);

        int width = Mathf.Abs(positionB.x - positionA.x) + 1;
        int height = Mathf.Abs(positionB.z - positionA.z) + 1;

        ForeachTile((Vector3 position, Vector3Int gridPosition) =>
        {
            FarmTile tile = Instantiate(tilePrefab, position, Quaternion.identity, transform);

            tile.GridPosition = new Vector2Int(gridPosition.x, gridPosition.z);
            tile.tileType = GetTileType(gridPosition.x, gridPosition.z, width, height);
            
            tile.name = $"Tile_{tile.tileType}_{gridPosition.x}_{gridPosition.z}";

        });
    }

    private void ForeachTile(Action<Vector3, Vector3Int> tileStep)
    {
        Vector3Int positionA = ToGridPosition(pointA.position);
        Vector3Int positionB = ToGridPosition(pointB.position);


        int width = Mathf.Abs(positionB.x - positionA.x) + 1;
        int height = Mathf.Abs(positionB.z - positionA.z) + 1;

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                Vector3 worldPosition = pointA.position + new Vector3(x * tileSize, transform.position.y, z * tileSize) + Vector3.one * tileSize * .5f;

                Vector3Int gridPosition = new Vector3Int(x, 0, z);

                tileStep(worldPosition, gridPosition);
            }
        }
    }

    private Vector3Int ToGridPosition(Vector3 worldPosition)
    {
        Vector3 localPosition = worldPosition - pointA.position;
        int x = Mathf.FloorToInt(worldPosition.x / tileSize);
        int y = Mathf.FloorToInt(worldPosition.y / tileSize);
        int z = Mathf.FloorToInt(worldPosition.z / tileSize);
        return new Vector3Int(x, y, z);
    }

    private TileType GetTileType(int x, int y, int width, int height)
    {
        bool isLeft = x == 0;
        bool isRight = x == width - 1;
        bool isBottom = y == 0;
        bool isTop = y == height - 1;

        if (isTop && isLeft)
            return TileType.TopLeftCorner;
        if (isTop && isRight)
            return TileType.TopRightCorner;
        if (isBottom && isLeft)
            return TileType.BottomLeftCorner;
        if (isBottom && isRight)
            return TileType.BottomRightCorner;

        if (isTop)
            return TileType.TopEdge;
        if (isRight)
            return TileType.RightEdge;
        if (isLeft)
            return TileType.LeftEdge;
        if (isBottom)
            return TileType.BottomEdge;

        return TileType.Center;
    }
    private Color GetColor(int x, int y, int width, int height)
    {
        bool isLeft = x == 0;
        bool isRight = x == width - 1;
        bool isBottom = y == 0;
        bool isTop = y == height - 1;

        // Cantos
        if (isTop && isLeft)
            return topLeftCorner;

        if (isTop && isRight)
            return topRightCorner;

        if (isBottom && isLeft)
            return bottomLeftCorner;

        if (isBottom && isRight)
            return bottomRightCorner;

        // Bordas
        if (isTop)
            return topEdge;

        if (isRight)
            return rightEdge;

        if (isLeft)
            return leftEdge;

        if (isBottom)
            return bottomEdge;

        // Centro / interior
        return centerColor;
    }


    private void OnDrawGizmos()
    {
        if(pointA == null || pointB == null)
            return;

        Vector3Int positionA = ToGridPosition(pointA.position);
        Vector3Int positionB = ToGridPosition(pointB.position);

        int width = Mathf.Abs(positionB.x - positionA.x) + 1;
        int height = Mathf.Abs(positionB.z - positionA.z) + 1;

        

        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                Gizmos.color = GetColor(x, z, width, height);
                Vector3 worldPosition = pointA.position + new Vector3(x * tileSize, transform.position.y, z * tileSize) + Vector3.one * tileSize * .5f;
                Gizmos.DrawWireCube(worldPosition, new Vector3(tileSize, tileSize, tileSize));
            }
        }

    }
}
