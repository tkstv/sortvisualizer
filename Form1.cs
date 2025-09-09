using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.CodeDom;

namespace sortvisualizer
{
    public partial class Form1 : Form
    {
        private List<int> unsorted = new List<int>();
        private Stack<List<int>> history = new Stack<List<int>>();
        private Dictionary<int, Brush> colMap = new Dictionary<int, Brush>();

        private bool isSorting = false;
        private bool isPaused = false;
        private int currentIndex = 0;
        private int innerIndex = 0;

        public Form1()
        {
            InitializeComponent(); 
            comboBox1.Items.Add("Метод на мехурчето");
            comboBox1.Items.Add("Сортиране чрез вмъкване");
            comboBox1.Items.Add("Сортиране чрез пряка селекция");
            comboBox1.SelectedIndex = 0;

            button3.Enabled = false;
            button2.Enabled = false;

            button1.Click += generate;
            button2.Click += play;
            button3.Click += undo;
            button4.Click += reset;

            panel1.GetType().GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.SetValue(panel1, true, null);

        }

        private void generate(object sender, EventArgs e)
        {
            history.Clear();
            currentIndex = 0;
            innerIndex = 0;
            isSorting = false;
            isPaused = false;
            button2.Enabled = true;
            button3.Enabled = false;
            colMap.Clear();

            Random rnd = new Random();
            
            var numbers = new List<int>();
            for (int i = 1; i <= 15; i++)
            {
                numbers.Add(i);
            }

            var shuffled = new List<int>();
            while (numbers.Count > 0)
            {
                int index = rnd.Next(numbers.Count);
                shuffled.Add(numbers[index]);
                numbers.RemoveAt(index);
            }

            unsorted = shuffled;


            int max = unsorted.Max();
            for (int val = 1; val <= max; val++)
            {
                int shade = (int)(255 * (float)val / max);
                Color color = Color.FromArgb(0, 255 - shade, shade);
                colMap[val] = new SolidBrush(color);
            }

            draw();
        }

        private async void play(object sender, EventArgs e)
        {
            if (isSorting || unsorted == null || unsorted.Count == 0) return;

            isSorting = true;
            isPaused = false;

            button1.Enabled = false;
            button2.Enabled = false;
            button3.Enabled = true;
            button4.Enabled = false;

            await sort(comboBox1.SelectedItem.ToString());

            isSorting = false;
            if (!isPaused)
            {
                button2.Enabled = false;
            }
            button1.Enabled = true;
            button4.Enabled = true;
        }
        private async Task sort(string algo)
        {
            switch (algo)
            {
                case "Метод на мехурчето":
                    await bubbleSort();
                    break;
                case "Сортиране чрез вмъкване":
                    await insertionSort();
                    break;
                case "Сортиране чрез пряка селекция":
                    await selectionSort();
                    break;
            }

            currentIndex = 0;
            innerIndex = 0;
        }

        private async Task bubbleSort()
        {
            int n = unsorted.Count;

            for (; currentIndex < n - 1; currentIndex++)
            {
                for (; innerIndex < n - currentIndex - 1; innerIndex++)
                {
                    if (isPaused) return;

                    if (unsorted[innerIndex] > unsorted[innerIndex + 1])
                    {
                        history.Push(new List<int>(unsorted));
                        int temp = unsorted[innerIndex];
                        unsorted[innerIndex] = unsorted[innerIndex + 1];
                        unsorted[innerIndex + 1] = temp;
                        draw(innerIndex, innerIndex + 1);
                        await Task.Delay(150);
                    }
                }
                innerIndex = 0;
            }

            currentIndex = 0;
            innerIndex = 0;
            draw(-1,-1);
        }

        private async Task insertionSort()
        {
            for (int i = 1; i < unsorted.Count; i++)
            {
                int key = unsorted[i];
                int j = i - 1;

                while (j >= 0 && unsorted[j] > key)
                {
                    if (isPaused) return;
                    history.Push(new List<int>(unsorted));
                    unsorted[j + 1] = unsorted[j];
                    j--;

                    draw(j + 1, i);
                    await Task.Delay(150);
                }

                history.Push(new List<int>(unsorted));
                unsorted[j + 1] = key;

                draw(j + 1, i);
                await Task.Delay(150);
            }
            draw(-1, -1);
        }
        private async Task selectionSort()
        {
            int n = unsorted.Count;

            for (int i = 0; i < n - 1; i++)
            {
                int minIdx = i;

                for (int j = i + 1; j < n; j++)
                {
                    if (isPaused) return;
                    if (unsorted[j] < unsorted[minIdx])
                    {
                        minIdx = j;
                    }
                    draw(i, j);
                    await Task.Delay(100);
                }

                if (minIdx != i)
                {
                    history.Push(new List<int>(unsorted));
                    int temp = unsorted[i];
                    unsorted[i] = unsorted[minIdx];
                    unsorted[minIdx] = temp;
                }

                draw(i, minIdx);
                await Task.Delay(150);
            }
            draw(-1, -1);
        }


        private void undo(object sender, EventArgs e)
        {
            if (history.Count > 0)
            {
                unsorted = history.Pop();
                draw();
                isPaused = true;
                isSorting = false;
                button2.Enabled = true;
            }

            if (history.Count == 0)
            {
                button3.Enabled = false;
            }
        }

        private void reset(object sender, EventArgs e)
        {
            if (history.Count == 0) return;

            List<int> firstState = null;
            while (history.Count > 0)
            {
                firstState = history.Pop();
            }

            if (firstState != null)
            {
                unsorted = new List<int>(firstState);
            }

            currentIndex = 0;
            innerIndex = 0;
            isSorting = false;
            isPaused = false;
            draw();

            button1.Enabled = true;
            button2.Enabled = true;
            button3.Enabled = false;
        }

        private void draw(int highlight1 = -1, int highlight2 = -1)
        {
            Bitmap bmp = new Bitmap(panel1.Width, panel1.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);

                if (unsorted == null || unsorted.Count == 0)
                {
                    panel1.BackgroundImage = bmp;
                    return;
                }

                int barWidth = panel1.Width / unsorted.Count;
                int maxVal = unsorted.Max();

                using Font font = new Font("Arial", 10);
                using StringFormat sf = new StringFormat();

                for (int i = 0; i < unsorted.Count; i++)
                {
                    float heightRatio = (float)unsorted[i] / maxVal;
                    int barHeight = (int)(panel1.Height * heightRatio);
                    Rectangle rect = new Rectangle(i * barWidth, panel1.Height - barHeight - 20, barWidth, barHeight);

                    Brush brush = (i == highlight1 || i == highlight2)
                        ? Brushes.Red
                        : colMap[unsorted[i]];

                    g.FillRectangle(brush, rect);
                    g.DrawRectangle(Pens.Black, rect);

                    Rectangle textRect = new Rectangle(i * barWidth, panel1.Height - 20, barWidth, 20);
                    g.DrawString(unsorted[i].ToString(), font, Brushes.Black, textRect, sf);
                }
            }

            panel1.BackgroundImage = bmp;
        }
    }
}
