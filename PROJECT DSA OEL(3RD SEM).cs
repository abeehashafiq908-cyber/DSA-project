using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace StudentMarksAnalyzer
{
    public partial class Form1 : Form
    {
        List<int> marks = new List<int>();

        public Form1()
        {
            InitializeComponent();

            btnAdd.Click += btnAdd_Click;
            btnFrequency.Click += btnFrequency_Click;
            btnLinear.Click += btnLinear_Click;
            btnBinary.Click += btnBinary_Click;
            btnSort.Click += btnSort_Click;
            button5.Click += button5_Click;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtMarks.Text, out int n)
                && n >= 0 && n <= 100)
            {
                marks.Add(n);
                listBox1.Items.Add(n);
                txtMarks.Clear();
                lblResult.Text = "Result: Added";
            }
            else
                lblResult.Text = "Enter marks from 0 to 100.";
        }

        private bool GetSearch(out int n)
        {
            if (int.TryParse(txtSearch.Text, out n)
                && n >= 0 && n <= 100)
                return true;

            lblResult.Text = "Enter a search mark from 0 to 100.";
            return false;
        }

        private void btnFrequency_Click(object sender, EventArgs e)
        {
            if (!GetSearch(out int n)) return;

            int count = 0;
            foreach (int m in marks)
                if (m == n) count++;

            lblResult.Text = "Frequency: " + count;
        }

        private void btnLinear_Click(object sender, EventArgs e)
        {
            if (!GetSearch(out int n)) return;

            foreach (int m in marks)
            {
                if (m == n)
                {
                    lblResult.Text = "Found";
                    return;
                }
            }
            lblResult.Text = "Not Found";
        }

        private void btnBinary_Click(object sender, EventArgs e)
        {
            if (!GetSearch(out int n)) return;

            List<int> a = new List<int>(marks);
            a.Sort();

            int low = 0, high = a.Count - 1;

            while (low <= high)
            {
                int mid = (low + high) / 2;

                if (a[mid] == n)
                {
                    lblResult.Text = "Found";
                    return;
                }
                if (a[mid] < n) low = mid + 1;
                else high = mid - 1;
            }
            lblResult.Text = "Not Found";
        }

        private void btnSort_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < marks.Count - 1; i++)
            {
                for (int j = 0; j < marks.Count - i - 1; j++)
                {
                    if (marks[j] > marks[j + 1])
                    {
                        int temp = marks[j];
                        marks[j] = marks[j + 1];
                        marks[j + 1] = temp;
                    }
                }
            }

            listBox1.Items.Clear();
            foreach (int m in marks) listBox1.Items.Add(m);

            lblResult.Text = "Sorted successfully";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            marks.Clear();
            listBox1.Items.Clear();
            txtMarks.Clear();
            txtSearch.Clear();
            lblResult.Text = "Result:";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}