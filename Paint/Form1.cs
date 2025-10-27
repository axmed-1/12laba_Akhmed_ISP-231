namespace Paint
{
    public partial class Form1 : Form
    {
        private bool isMouse;

        public Form1()
        {
            InitializeComponent();
        }
        private class ArrayPoints
        {
            private int x = 0;
            private Point[] points;
            private int index;

            public ArrayPoints(int size)
            {
                if (size <= 0) { size = 2}
                points = new Point[size];
            }
            public void SetPoint(int x, int y)
            {
                if (index >= points.Length)
                    index = 0;
                points[index] = new Point(x, y);
                index++;
            }
            public void ResetPoints()
            {
                index = 0;
            }
            public int CountPoints()
            {
               return index;

            }
            public Point[] GetPoints()
            {
                return points;
            }
        }
        private ArrayPoints arrayPoints = new ArrayPoints(2);
        Bitmap map = new Bitmap(100,100);
        Graphics graphics;
        Pen pen = new Pen(Color.Black, 3f);
        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void panel2_MouseDown(object sender, MouseEventArgs e)
        {
            isMouse = true;
        }

        private void panel2_MouseUp(object sender, MouseEventArgs e)
        {
            isMouse = false;
        }

        private void panel2_MouseMove(object sender, MouseEventArgs e)
        {

        }
    }
}
