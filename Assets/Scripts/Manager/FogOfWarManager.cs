using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections;
using System.Collections.Generic;

public class FogOfWar : MonoBehaviour
{
    public Tilemap fogTilemap;           // The tilemap used for the fog
    public Tilemap backgroundTilemap;    // The background tilemap that the fog should cover
    public TileBase fogTile;             // The rule tile used to represent fog
    public string playerTag = "Player";  // Tag assigned to the player
    public float revealRadius = 5f;      // The radius around the player where fog is cleared
    public float fogRegenerationRadius = 7f; // Radius around the player where fog can regenerate
    public LayerMask obstacleMask;       // LayerMask for obstacles like walls
    public float fadeDuration = 0.5f;    // Duration of the fade-out effect in seconds

    private Transform player;            // The player's transform
    private Vector3Int previousPlayerPosition; // To track the player's previous position
    private HashSet<Vector3Int> revealedTiles = new HashSet<Vector3Int>(); // Store revealed tiles

    private void Start()
    {
        // Find the player object by tag
        player = GameObject.FindGameObjectWithTag(playerTag)?.transform;

        if (player == null)
        {
            Debug.LogError("Player not found. Make sure the player has the correct tag.");
            return;
        }

        // Cover the entire background map with fog at the start of the game
        CoverBackgroundWithFog();

        // Initialize the previous player position
        previousPlayerPosition = fogTilemap.WorldToCell(player.position);
    }

    private void Update()
    {
        if (player != null)
        {
            Vector3Int currentPlayerPosition = fogTilemap.WorldToCell(player.position);

            // Reveal new tiles as the player moves
            RevealTilesAroundPlayer();


        }
    }

    void CoverBackgroundWithFog()
    {
        // Loop through each cell in the background tilemap's bounds and set the fog tile
        foreach (var position in backgroundTilemap.cellBounds.allPositionsWithin)
        {
            if (backgroundTilemap.HasTile(position))  // Only cover tiles that exist in the background
            {
                fogTilemap.SetTile(position, fogTile);
            }
        }
        // Refresh the entire fog tilemap to apply the rules
        fogTilemap.RefreshAllTiles();
    }

    void RevealTilesAroundPlayer()
    {
        Vector3Int playerPosition = fogTilemap.WorldToCell(player.position);
        int revealRadiusInTiles = Mathf.CeilToInt(revealRadius / fogTilemap.cellSize.x);

        for (int x = -revealRadiusInTiles; x <= revealRadiusInTiles; x++)
        {
            for (int y = -revealRadiusInTiles; y <= revealRadiusInTiles; y++)
            {
                Vector3Int tilePos = new Vector3Int(playerPosition.x + x, playerPosition.y + y, 0);

                // Calculate distance from the player's position to the current tile
                float distanceToPlayer = Vector3.Distance(playerPosition, tilePos);

                // Check if the tile is within the circular reveal radius
                if (distanceToPlayer <= revealRadiusInTiles)
                {
                    if (IsTileVisible(tilePos))
                    {
                        if (fogTilemap.HasTile(tilePos))
                        {
                            StartCoroutine(FadeOutTile(tilePos)); // Start fading out the tile
                            revealedTiles.Add(tilePos); // Add the tile to the list of revealed tiles
                        }
                    }
                }
            }
        }
    }


    bool IsTileVisible(Vector3Int tilePos)
    {
        Vector3 tileWorldPos = fogTilemap.CellToWorld(tilePos) + new Vector3(0.5f, 0.5f, 0);
        Vector2 direction = (Vector2)(tileWorldPos - player.position);

        RaycastHit2D hit = Physics2D.Raycast(player.position, direction, direction.magnitude, obstacleMask);

        if (hit.collider != null && !hit.collider.gameObject.CompareTag("Player"))
        {
            return false;
        }

        return true;
    }



    IEnumerator FadeOutTile(Vector3Int tilePos)
    {
        float elapsed = 0f;
        Color initialColor = fogTilemap.GetColor(tilePos);
        Color targetColor = new Color(initialColor.r, initialColor.g, initialColor.b, 0f); // Target color is fully transparent

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / fadeDuration;
            fogTilemap.SetColor(tilePos, Color.Lerp(initialColor, targetColor, t));
            yield return null;
        }

        // After fading out, remove the tile
        fogTilemap.SetTile(tilePos, null);
        fogTilemap.RefreshTile(tilePos);
    }
}
