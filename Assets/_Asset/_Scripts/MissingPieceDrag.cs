using UnityEngine;

public class MissingPieceDrag : MonoBehaviour
{
    public Vector3 startPosition;
    public Vector3 correnctPosition;
    public Vector3 offset;
    public float snapDistance = 0.5f;

    private bool isDragging;
    private bool isPlaced;
    private Camera mainCamera;
    private SpriteRenderer spriteRenderer;
    private Collider2D collider2D;
    private int normalOrder;
    private int dragOrder = 100;
    private static MissingPieceDrag draggingPiece;

    private void Awake()
    {
        mainCamera = Camera.main;
        spriteRenderer = GetComponent<SpriteRenderer>();
        collider2D = GetComponent<Collider2D>();
    }

    public void Setup(Vector3 correctPosition, Vector3 initialPosition)
    {
        correnctPosition = correctPosition;
        startPosition = initialPosition;
        transform.position = initialPosition;

        if (spriteRenderer != null)
        {
            normalOrder = spriteRenderer.sortingOrder;
        }

        isDragging = false;
        isPlaced = false;

        if (collider2D != null)
        {
            collider2D.enabled = true;
        }
    }

    private void Update()
    {
        if (isPlaced)
        {
            return;
        }

        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        if (mainCamera == null)
        {
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            Vector3 mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = transform.position.z;
            MissingPieceDrag topPiece = GetTopPieceUnderMouse(mousePos);

            if (topPiece == this)
            {
                isDragging = true;
                draggingPiece = this;
                offset = transform.position - mousePos;

                if (spriteRenderer != null)
                {
                    spriteRenderer.sortingOrder = dragOrder;
                }
            }
        }

        if (Input.GetMouseButton(0) && isDragging && draggingPiece == this)
        {
            Vector3 mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = transform.position.z;
            transform.position = mousePos + offset;
        }

        if (Input.GetMouseButtonUp(0) && isDragging && draggingPiece == this)
        {
            isDragging = false;
            draggingPiece = null;

            if (spriteRenderer != null)
            {
                spriteRenderer.sortingOrder = normalOrder;
            }

            float distance = Vector3.Distance(transform.position, correnctPosition);
            if (distance <= snapDistance)
            {
                transform.position = correnctPosition;
                startPosition = correnctPosition;
                isPlaced = true;

                if (collider2D != null)
                {
                    collider2D.enabled = false;
                }

                if (GameManger.Instance != null)
                {
                    GameManger.Instance.PiecePlaced();
                }
            }
            else
            {
                Debug.Log("Piece not placed correctly. Returning to start position.");
                transform.position = startPosition;
            }
        }
    }
    private static MissingPieceDrag GetTopPieceUnderMouse(Vector3 mousePosition)
    {
        Collider2D[] colliders = Physics2D.OverlapPointAll(mousePosition);
        MissingPieceDrag topPiece = null;
        int topOrder = int.MinValue;

        foreach (Collider2D col in colliders)
        {
            MissingPieceDrag piece = col.GetComponent<MissingPieceDrag>();
            if (piece != null && piece.spriteRenderer != null)
            {
                int order = piece.spriteRenderer.sortingOrder;
                if (order > topOrder)
                {
                    topOrder = order;
                    topPiece = piece;
                }
            }
        }
        return topPiece;
    }
    private Vector3 GetMouseWorldPosition()
    {
        if (mainCamera == null)
        {
            mainCamera = Camera.main;
        }

        Vector3 mousePosition = Input.mousePosition;
        mousePosition.z = Mathf.Abs(GetComponent<Camera>().transform.position.z);
        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(mousePosition);
        worldPosition.z = transform.position.z;
        return worldPosition;
    }
}
