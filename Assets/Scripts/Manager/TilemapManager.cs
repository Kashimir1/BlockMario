using UnityEngine;
using UnityEngine.Tilemaps;

public class TilemapManager : MonoBehaviour
{
    public Tilemap[] tilemaps;

    private void Start()
    {
        ReapplyRuleTiles();
    }

    private void ReapplyRuleTiles()
    {
        foreach (Tilemap tilemap in tilemaps)
        {
            foreach (var position in tilemap.cellBounds.allPositionsWithin)
            {
                TileBase tile = tilemap.GetTile(position);
                if (tile is RuleTile)
                {
                    tilemap.RefreshTile(position);
                }
            }
        }
    }
}
