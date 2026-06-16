using UnityEngine;

public class EndlessGround : MonoBehaviour
{
    public Transform player;
    public Transform[] groundTiles;

    public float tileLength = 40f;

    private Vector3[] startingPositions;

    private void Awake()
    {
        startingPositions = new Vector3[groundTiles.Length];

        for (int i = 0; i < groundTiles.Length; i++)
        {
            startingPositions[i] = groundTiles[i].position;
        }
    }

    private void Update()
    {
        if (player == null || groundTiles.Length == 0) return;

        foreach (Transform tile in groundTiles)
        {
            if (player.position.z - tile.position.z > tileLength)
            {
                MoveTileForward(tile);
            }
        }
    }

    private void MoveTileForward(Transform tile)
    {
        float farthestZ = groundTiles[0].position.z;

        foreach (Transform otherTile in groundTiles)
        {
            if (otherTile.position.z > farthestZ)
            {
                farthestZ = otherTile.position.z;
            }
        }

        tile.position = new Vector3(
            tile.position.x,
            tile.position.y,
            farthestZ + tileLength
        );
    }

    public void ResetGround()
    {
        for (int i = 0; i < groundTiles.Length; i++)
        {
            groundTiles[i].position = startingPositions[i];
        }
    }
}