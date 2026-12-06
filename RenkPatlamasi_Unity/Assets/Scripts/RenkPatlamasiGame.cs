using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RenkPatlamasiGame : MonoBehaviour
{
    public TMP_Text levelText, scoreText, targetText, movesText, messageText;
    public RectTransform boardRoot;
    public Button nextButton;
    public int columns = 7, rows = 8;

    readonly Color[] palette = {
        new Color32(239,83,80,255), new Color32(66,165,245,255),
        new Color32(102,187,106,255), new Color32(255,202,40,255),
        new Color32(171,71,188,255), new Color32(255,112,67,255)
    };
    readonly List<Button> cells = new List<Button>();
    int[,] grid;
    int level = 1, score = 0, moves = 18, target = 290;
    bool gameLocked = false;
    Vector2Int selected = new Vector2Int(-1, -1);

    void Start() { NewLevel(1); }

    void NewLevel(int number)
    {
        level = Mathf.Clamp(number, 1, 30);
        moves = Mathf.Max(14, 20 - (level - 1) / 5);
        target = 250 + level * 40;
        score = 0;
        gameLocked = false;
        selected = new Vector2Int(-1, -1);
        if (nextButton) nextButton.gameObject.SetActive(false);
        if (messageText) messageText.text = "Aynı renkten en az 3 taşı eşleştir!";
        BuildBoard();
        Refresh();
    }

    void BuildBoard()
    {
        foreach (Button button in cells) if (button) Destroy(button.gameObject);
        cells.Clear();
        grid = new int[columns, rows];
        if (!boardRoot) return;
        GridLayoutGroup layout = boardRoot.GetComponent<GridLayoutGroup>();
        if (!layout) layout = boardRoot.gameObject.AddComponent<GridLayoutGroup>();
        layout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        layout.constraintCount = columns;
        layout.spacing = new Vector2(7, 7);
        layout.cellSize = new Vector2(76, 76);
        layout.childAlignment = TextAnchor.MiddleCenter;

        for (int y = 0; y < rows; y++)
        for (int x = 0; x < columns; x++)
        {
            int c = Random.Range(0, palette.Length);
            while ((x >= 2 && grid[x-1,y] == c && grid[x-2,y] == c) ||
                   (y >= 2 && grid[x,y-1] == c && grid[x,y-2] == c)) c = Random.Range(0, palette.Length);
            grid[x,y] = c;
            GameObject tile = new GameObject("Renk Tasi", typeof(RectTransform), typeof(Image), typeof(Button));
            tile.transform.SetParent(boardRoot, false);
            tile.GetComponent<Image>().color = palette[c];
            Button button = tile.GetComponent<Button>();
            int tx = x, ty = y;
            button.onClick.AddListener(() => Tap(tx, ty));
            cells.Add(button);
        }
    }

    void Tap(int x, int y)
    {
        if (gameLocked || moves <= 0) return;
        if (selected.x < 0) { selected = new Vector2Int(x,y); Highlight(x,y,true); return; }
        Vector2Int first = selected;
        Highlight(first.x, first.y, false);
        selected = new Vector2Int(-1,-1);
        if (Mathf.Abs(first.x-x) + Mathf.Abs(first.y-y) != 1)
        { selected = new Vector2Int(x,y); Highlight(x,y,true); return; }
        Swap(first.x, first.y, x, y);
        if (FindMatches().Count == 0)
        {
            Swap(first.x, first.y, x, y);
            if (messageText) messageText.text = "Eşleşme yok. Yan yana iki taşı değiştir!";
            return;
        }
        moves--;
        ResolveMatches();
    }

    void Swap(int x1,int y1,int x2,int y2)
    {
        int temp=grid[x1,y1]; grid[x1,y1]=grid[x2,y2]; grid[x2,y2]=temp; DrawBoard();
    }
    void Highlight(int x,int y,bool active)
    {
        int i=y*columns+x;
        if(i>=0 && i<cells.Count) cells[i].transform.localScale=active?Vector3.one*0.88f:Vector3.one;
    }

    HashSet<Vector2Int> FindMatches()
    {
        HashSet<Vector2Int> found = new HashSet<Vector2Int>();
        for(int y=0;y<rows;y++) for(int x=0;x<columns;x++)
        {
            int c=grid[x,y], run=1;
            while(x+run<columns && grid[x+run,y]==c) run++;
            if(run>=3) for(int k=0;k<run;k++) found.Add(new Vector2Int(x+k,y));
            run=1;
            while(y+run<rows && grid[x,y+run]==c) run++;
            if(run>=3) for(int k=0;k<run;k++) found.Add(new Vector2Int(x,y+k));
        }
        return found;
    }

    void ResolveMatches()
    {
        HashSet<Vector2Int> matches=FindMatches();
        int safety=0;
        while(matches.Count>0 && safety++<30)
        {
            score += matches.Count*50;
            foreach(Vector2Int p in matches) grid[p.x,p.y]=-1;
            for(int x=0;x<columns;x++)
            {
                int write=0;
                for(int y=0;y<rows;y++) if(grid[x,y]>=0) grid[x,write++]=grid[x,y];
                while(write<rows) grid[x,write++]=Random.Range(0,palette.Length);
            }
            matches=FindMatches();
        }
        DrawBoard(); Refresh();
        if(score>=target)
        {
            gameLocked=true; SetTilesInteractable(false);
            if(level==30) { if(messageText) messageText.text="TEBRİKLER! 30 SEVİYENİN TAMAMINI BİTİRDİN! 🏆"; }
            else { if(messageText) messageText.text="HARİKA! SEVİYE TAMAMLANDI! ⭐"; if(nextButton) nextButton.gameObject.SetActive(true); }
        }
        else if(moves<=0)
        {
            gameLocked=true; SetTilesInteractable(false);
            if(messageText) messageText.text="HAMLELER BİTTİ! Yeniden dene.";
        }
    }
    void SetTilesInteractable(bool value) { foreach(Button b in cells) if(b) b.interactable=value; }
    void DrawBoard()
    {
        if(cells.Count!=columns*rows) return;
        for(int y=0;y<rows;y++) for(int x=0;x<columns;x++)
            cells[y*columns+x].GetComponent<Image>().color=palette[Mathf.Max(0,grid[x,y])];
    }
    void Refresh()
    {
        if(levelText) levelText.text="SEVİYE "+level+" / 30";
        if(scoreText) scoreText.text="PUAN "+score;
        if(targetText) targetText.text="HEDEF "+target;
        if(movesText) movesText.text="HAMLE "+moves;
    }
    public void NextLevel() { if(level<30 && gameLocked && score>=target) NewLevel(level+1); }
    public void RestartLevel() { NewLevel(level); }
}
