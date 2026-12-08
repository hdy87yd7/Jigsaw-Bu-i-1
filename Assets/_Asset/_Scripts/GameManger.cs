using UnityEngine;

public class GameManger : MonoBehaviour
{
    public static GameManger Instance;
    [Header("Level")]
    public MissingPieceLevel [] levels;
    public int currentLevelIndex = 0;

    [Header("prefab")]
    public GameObject PiecePrefab;

     [Header("parent")]
    public Transform PieceParent; //chua vi tri manh ghep tao ra

    [Header("BoardArea")]
    public Transform BoardArea; //chua vi tri manh ghep hien thi ben trong

    [Header("TrayArea")]
    public Transform TrayArea; //chua vi tri manh ghep trong khay
    public float TraySpaceX;

    private Sprite [] puzzleSprite; //chua cac manh ghep sau khi cat anh nho
    private int columns, rows; //luu so cot va so hang cua manh ghep

    private float BoardScale = 1f; //bien luu ty le cho anh khop voi board
    private int placedPieceCount;
    private bool levelCompleted;

    private void Awake()
    {
        Instance = this; //de script khac co the goi den GameManger.Instance de truy cap cac bien va ham trong GameManger
    }

    private void Start()
    {
        currentLevelIndex = PlayerPrefs.GetInt("CurrentLevel", 0); //lay level hien tai tu PlayerPrefs, neu khong co thi mac dinh la 0
        LoadLevel(currentLevelIndex); //goi ham LoadLevel de load level hien tai
    }

    private void LoadLevel(int levelIndex)
    {
        currentLevelIndex = levelIndex; //cap nhat level hien tai
        placedPieceCount = 0;
        levelCompleted = false;
        ClearBoard(); //goi ham ClearBoard de xoa cac manh ghep cu
        if(levelIndex < 0 || levelIndex >= levels.Length) //kiem tra levelIndex hop le
        {
            Debug.LogError("Level index out of range!"); //neu khong hop le thi in ra loi
            return;
        }
        MissingPieceLevel level = levels[levelIndex]; //lay level tu mang levels
        columns = level.columns; //cap nhat so cot
        rows = level.rows; //cap nhat so hang
        puzzleSprite = CreatePuzzlePieces(level.puzzleImage, columns, rows); //goi ham CreatePuzzlePieces de cat anh thanh cac manh ghep
        if(puzzleSprite == null || puzzleSprite.Length == 0) //kiem tra neu khong co manh ghep nao duoc tao ra
        {
            Debug.LogError("No puzzle pieces created!"); //in ra loi
            return;
        }

        SpawnPuzzlePiecesOnBoard(); //goi ham SpawnPuzzlePieces de hien thi cac manh ghep tren man hinh
    }

    public void PiecePlaced()
    {
        if (levelCompleted)
        {
            return;
        }

        placedPieceCount++;
        if (placedPieceCount >= puzzleSprite.Length)
        {
            levelCompleted = true;
            Debug.Log("Level completed: " + levels[currentLevelIndex].levelName);
            StartCoroutine(LoadNextLevelAfterDelay());
        }
    }

    private System.Collections.IEnumerator LoadNextLevelAfterDelay()
    {
        yield return new WaitForSeconds(1f);

        int nextLevelIndex = currentLevelIndex + 1;
        if (nextLevelIndex < levels.Length)
        {
            PlayerPrefs.SetInt("CurrentLevel", nextLevelIndex);
            PlayerPrefs.Save();
            LoadLevel(nextLevelIndex);
        }
        else
        {
            Debug.Log("All levels completed!");
        }
    }

    private Sprite[] CreatePuzzlePieces(Texture2D puzzleImage, int columns, int rows)
    {
        if (puzzleImage == null)
        {
            Debug.LogError("Puzzle image is null!");
            return null;
        }

        Sprite[] pieces = new Sprite[columns * rows]; //tao mang de luu cac manh ghep
        int pieceWidth = puzzleImage.width / columns; //tinh chieu rong cua manh ghep
        int pieceHeight = puzzleImage.height / rows; //tinh chieu cao cua manh ghep
        int index = 0; //bien de luu chi so cua manh ghep trong mang
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                float x = col * pieceWidth; //tinh vi tri x cua manh ghep
                float y = puzzleImage.height - ((row + 1) * pieceHeight); //tinh vi tri y cua manh ghep
                Rect rect = new Rect(x, y, pieceWidth, pieceHeight); //tao hinh chu nhat de cat anh
                pieces[index] = Sprite.Create(puzzleImage, rect, new Vector2(0.5f, 0.5f), 100f); //tao sprite tu hinh chu nhat va luu vao mang
                index++; //tang chi so cua manh ghep
            }
        }

        return pieces; //tra ve mang cac manh ghep
    }
    private void SpawnPuzzlePiecesOnBoard()
    {
        if (puzzleSprite == null || puzzleSprite.Length == 0)
        {
            Debug.LogError("No puzzle pieces to spawn!");
            return;
        }
        float pieceWidth = puzzleSprite[0].rect.width / puzzleSprite[0].pixelsPerUnit; //lay chieu rong cua manh ghep dau tien
        float pieceHeight = puzzleSprite[0].rect.height / puzzleSprite[0].pixelsPerUnit; //lay chieu cao cua manh ghep dau tien

        if(BoardArea != null)
        {
            float boardWidth = pieceWidth * columns; //tinh chieu rong cua board
            float boardHeight = pieceHeight * rows; //tinh chieu cao cua board
            float scaleX = BoardArea.localScale.x / boardWidth; //tinh ty le scale theo chieu rong
            float scaleY = BoardArea.localScale.y / boardHeight; //tinh ty le scale theo chieu cao

            BoardScale = Mathf.Min(scaleX, scaleY); //lay ty le nho nhat de khong bi cat anh
        }    
        pieceWidth *= BoardScale; //cap nhat chieu rong cua manh ghep theo ty le
        pieceHeight *= BoardScale; //cap nhat chieu cao cua manh ghep theo ty le

        for (int i = 0; i < puzzleSprite.Length; i++)
        {
            Vector3 correctPosition = GetPiecePosition(i, pieceWidth, pieceHeight); //tinh vi tri cua manh ghep tren board
            Vector3 startPosition = GetTrayPosition(i); //tinh vi tri cua manh ghep trong khay
            GameObject piece = Instantiate(PiecePrefab, PieceParent); //tao manh ghep tu prefab va dat vao vi tri tinh duoc
            piece.transform.position = startPosition; //dat vi tri cho manh ghep
            piece.transform.localScale = Vector3.one * BoardScale; //dat ty le cho manh ghep
            SpriteRenderer sr = piece.GetComponent<SpriteRenderer>(); //lay component SpriteRenderer cua manh ghep
            if (sr == null)
            {
                sr = piece.AddComponent<SpriteRenderer>(); //them component SpriteRenderer vao manh ghep
            }
            sr.sprite = puzzleSprite[i]; //gan sprite cho manh ghep 
            sr.sortingOrder = 10; //dat sorting order de hien thi tren cung

            BoxCollider2D collider2D = piece.GetComponent<BoxCollider2D>(); //lay component BoxCollider2D cua manh ghep
            if (collider2D == null)
            {
                collider2D = piece.AddComponent<BoxCollider2D>(); //them component BoxCollider2D vao manh ghep
            }
            collider2D.offset = Vector2.zero; //dat offset cua collider bang 0
            collider2D.size = puzzleSprite[i].bounds.size; //dat size cua collider bang size cua sprite

            MissingPieceDrag drag = piece.GetComponent<MissingPieceDrag>();
            if (drag == null)
            {
                drag = piece.AddComponent<MissingPieceDrag>();
            }
            if (drag != null)
            {
                drag.Setup(correctPosition, startPosition);
            }
        }  
    }
    private Vector3 GetTrayPosition(int index)
    {
        Vector3 centerPosition = TrayArea ? TrayArea.position : new Vector3(0f, 0f, 0f); //lay vi tri tam cua khay
        int totalPieces = puzzleSprite.Length; //lay tong so manh ghep
        float totalWidth = (totalPieces - 1) * TraySpaceX; //tinh tong chieu rong cua cac manh ghep trong khay
        float startX = centerPosition.x - totalWidth / 2f; //tinh vi tri x bat dau cua manh ghep trong khay
        float x = startX + (index * TraySpaceX); //tinh vi tri x cua manh ghep trong khay
        float y = centerPosition.y; //vi tri y cua manh ghep trong khay bang vi tri tam cua khay
        return new Vector3(x, y, 0f); //tra ve vi tri cua manh ghep trong khay
    }
    private Vector3 GetPiecePosition(int index, float pieceWidth, float pieceHeight)
    {
        int row = index / columns; //tinh hang cua manh ghep
        int col = index % columns; //tinh cot cua manh ghep
        Vector3 centerPosition = BoardArea ? BoardArea.position : Vector3.zero; //lay vi tri tam cua board
        float x = centerPosition.x + (col - (columns - 1) / 2f) * pieceWidth; //tinh vi tri x cua manh ghep
        float y = centerPosition.y + ((rows - 1) / 2f - row) * pieceHeight; //tinh vi tri y cua manh ghep
        return new Vector3(x, y, 0f); //tra ve vi tri cua manh ghep
    }
    private void ClearBoard()
    {
        if(PieceParent == null) return; //neu PieceParent khong ton tai thi thoat
        for (int i = PieceParent.childCount - 1; i >= 0; i--) //duyet tat ca cac con cua PieceParent
        {
            Destroy(PieceParent.GetChild(i).gameObject); //xoa tung con
        }
    }

}
