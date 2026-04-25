using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace LifeGameGUI
{
    public partial class Form1 : Form
    {
        // 設定
        const int CellSize = 4; // 1セルの表示サイズ（ピクセル）
        int width, height;
        bool[,] grid;
        Timer timer;
        bool isPaused = false;

        public Form1()
        {
            // ウィンドウ設定
            this.Text = "Life Game: [Space]Pause/Start, [C]Clear, [G]GliderGun, [Mouse]Draw";
            this.DoubleBuffered = true;
            this.ClientSize = new Size(800, 600);

            width = this.ClientSize.Width / CellSize;
            height = this.ClientSize.Height / CellSize;
            grid = new bool[height, width];

            // タイマー設定 (約60FPS)
            timer = new Timer { Interval = 16 };
            timer.Tick += (s, e) => { if (!isPaused) UpdateLife(); Invalidate(); };
            timer.Start();

            // イベント登録
            this.MouseDown += OnMouseInput;
            this.MouseMove += OnMouseInput;
            this.KeyDown += OnKeyDown;
        }

        // 次の世代の計算
        private void UpdateLife()
        {
            bool[,] nextGrid = new bool[height, width];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int neighbors = 0;
                    for (int i = -1; i <= 1; i++)
                    {
                        for (int j = -1; j <= 1; j++)
                        {
                            if (i == 0 && j == 0) continue;
                            // トーラス構造（端のループ）
                            int ny = (y + i + height) % height;
                            int nx = (x + j + width) % width;
                            if (grid[ny, nx]) neighbors++;
                        }
                    }

                    if (grid[y, x]) nextGrid[y, x] = (neighbors == 2 || neighbors == 3);
                    else nextGrid[y, x] = (neighbors == 3);
                }
            }
            grid = nextGrid;
        }

        // 描画処理
        protected override void OnPaint(PaintEventArgs e)
        {
            using (Bitmap bmp = new Bitmap(width, height, PixelFormat.Format32bppPArgb))
            {
                BitmapData data = bmp.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, bmp.PixelFormat);
                unsafe
                {
                    int* ptr = (int*)data.Scan0;
                    for (int y = 0; y < height; y++)
                        for (int x = 0; x < width; x++)
                            ptr[y * width + x] = grid[y, x] ? unchecked((int)0xFF00FF00) : unchecked((int)0xFF000000); // 緑と黒
                }
                bmp.UnlockBits(data);

                // ニアレストネイバーでクッキリ拡大
                e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
                e.Graphics.DrawImage(bmp, 0, 0, this.ClientSize.Width, this.ClientSize.Height);
            }
        }

        // マウス入力処理
        private void OnMouseInput(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left || e.Button == MouseButtons.Right)
            {
                int x = e.X / CellSize;
                int y = e.Y / CellSize;
                if (x >= 0 && x < width && y >= 0 && y < height)
                {
                    grid[y, x] = (e.Button == MouseButtons.Left);
                    Invalidate();
                }
            }
        }

        // キーボード入力処理
        private void OnKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space) isPaused = !isPaused;
            if (e.KeyCode == Keys.C) grid = new bool[height, width];
            if (e.KeyCode == Keys.G) SeedGliderGun(10, 10);
        }

        private void SeedGliderGun(int startX, int startY)
        {
            string[] pattern = {
                "........................#...........",
                "......................#.#...........",
                "............##......##............##",
                "...........#...#....##............##",
                "##........#.....#...##..............",
                "##........#...#.##....#.#...........",
                "..........#.....#.......#...........",
                "...........#...#....................",
                "............##......................"
            };
            for (int y = 0; y < pattern.Length; y++)
                for (int x = 0; x < pattern[y].Length; x++)
                    if (pattern[y][x] == '#') grid[(startY + y) % height, (startX + x) % width] = true;
        }
    }
}
