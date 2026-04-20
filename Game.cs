namespace Oyun2048;

public class Game
{
    public int[,] Board { get; private set; } = new int[4, 4];
    public int Score { get; private set; }
    public bool GameOver { get; private set; }
    public bool Won { get; private set; }

    private readonly Random _random = new();

    public Game()
    {
        New();
    }

    public void New()
    {
        Board = new int[4, 4];
        Score = 0;
        GameOver = false;
        Won = false;
        AddRandom();
        AddRandom();
    }

    public void Move(string direction)
    {
        if (GameOver) return;

        bool moved = false;
        if (direction == "left") moved = MoveLeft();
        else if (direction == "right") moved = MoveRight();
        else if (direction == "up") moved = MoveUp();
        else if (direction == "down") moved = MoveDown();

        if (moved)
        {
            AddRandom();
            CheckWin();
            CheckGameOver();
        }
    }

    // Bir satiri/sutunu sola kaydirip birlestiren yardimci metot.
    // Tum yon metotlari bunu kullaniyor.
    private int[] Slide(int[] line)
    {
        // 1. Sifir olmayanlari sola topla
        int[] step1 = new int[4];
        int k = 0;
        for (int j = 0; j < 4; j++)
        {
            if (line[j] != 0)
            {
                step1[k] = line[j];
                k++;
            }
        }

        // 2. Yan yana esitleri birlestir
        for (int j = 0; j < 3; j++)
        {
            if (step1[j] != 0 && step1[j] == step1[j + 1])
            {
                step1[j] = step1[j] * 2;
                Score += step1[j];
                step1[j + 1] = 0;
            }
        }

        // 3. Tekrar sola topla (birlesmeden dogan bosluklar icin)
        int[] result = new int[4];
        int m = 0;
        for (int j = 0; j < 4; j++)
        {
            if (step1[j] != 0)
            {
                result[m] = step1[j];
                m++;
            }
        }
        return result;
    }

    private bool MoveLeft()
    {
        bool moved = false;
        for (int i = 0; i < 4; i++)
        {
            int[] line = new int[] { Board[i, 0], Board[i, 1], Board[i, 2], Board[i, 3] };
            int[] newLine = Slide(line);
            for (int j = 0; j < 4; j++)
            {
                if (Board[i, j] != newLine[j]) moved = true;
                Board[i, j] = newLine[j];
            }
        }
        return moved;
    }

    private bool MoveRight()
    {
        bool moved = false;
        for (int i = 0; i < 4; i++)
        {
            // Satiri ters oku, Slide'a ver, ters yaz
            int[] line = new int[] { Board[i, 3], Board[i, 2], Board[i, 1], Board[i, 0] };
            int[] newLine = Slide(line);
            for (int j = 0; j < 4; j++)
            {
                if (Board[i, 3 - j] != newLine[j]) moved = true;
                Board[i, 3 - j] = newLine[j];
            }
        }
        return moved;
    }

    private bool MoveUp()
    {
        bool moved = false;
        for (int j = 0; j < 4; j++)
        {
            int[] line = new int[] { Board[0, j], Board[1, j], Board[2, j], Board[3, j] };
            int[] newLine = Slide(line);
            for (int i = 0; i < 4; i++)
            {
                if (Board[i, j] != newLine[i]) moved = true;
                Board[i, j] = newLine[i];
            }
        }
        return moved;
    }

    private bool MoveDown()
    {
        bool moved = false;
        for (int j = 0; j < 4; j++)
        {
            int[] line = new int[] { Board[3, j], Board[2, j], Board[1, j], Board[0, j] };
            int[] newLine = Slide(line);
            for (int i = 0; i < 4; i++)
            {
                if (Board[3 - i, j] != newLine[i]) moved = true;
                Board[3 - i, j] = newLine[i];
            }
        }
        return moved;
    }

    private void AddRandom()
    {
        List<(int, int)> emptyCells = new List<(int, int)>();
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                if (Board[i, j] == 0) emptyCells.Add((i, j));
            }
        }

        if (emptyCells.Count == 0) return;

        int index = _random.Next(emptyCells.Count);
        int value = _random.Next(10) == 0 ? 4 : 2; // %10 ihtimalle 4, yoksa 2
        Board[emptyCells[index].Item1, emptyCells[index].Item2] = value;
    }

    private void CheckWin()
    {
        if (Won) return;
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                if (Board[i, j] == 2048) Won = true;
            }
        }
    }

    private void CheckGameOver()
    {
        // Bos hucre varsa oyun bitmemistir
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                if (Board[i, j] == 0) return;
            }
        }

        // Yatay veya dikey komsuda esit varsa oyun bitmemistir
        for (int i = 0; i < 4; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                if (Board[i, j] == Board[i, j + 1]) return;
                if (Board[j, i] == Board[j + 1, i]) return;
            }
        }

        GameOver = true;
    }

    // JSON'a cevirmek icin int[,] yerine int[][] kullaniyoruz
    public object ToResponse()
    {
        int[][] boardArray = new int[4][];
        for (int i = 0; i < 4; i++)
        {
            boardArray[i] = new int[4];
            for (int j = 0; j < 4; j++)
            {
                boardArray[i][j] = Board[i, j];
            }
        }

        return new
        {
            board = boardArray,
            score = Score,
            gameOver = GameOver,
            won = Won
        };
    }
}