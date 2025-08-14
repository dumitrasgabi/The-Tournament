using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace The_Tournament
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void LoadTeams()
        {
            listViewTeams.Items.Clear();
            if (!File.Exists("source.txt")) return;

            var lines = File.ReadAllLines("source.txt");
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split('|');
                if (parts.Length == 4)
                {
                    var item = new ListViewItem(parts);
                    listViewTeams.Items.Add(item);
                }
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            LoadTeams();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbID.Text) || string.IsNullOrWhiteSpace(tbName.Text) || string.IsNullOrWhiteSpace(tbCoef.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            var lines = File.Exists("source.txt") ? File.ReadAllLines("source.txt").ToList() : new List<string>();

            if (lines.Any(line => line.StartsWith(tbID.Text + "|")))
            {
                MessageBox.Show("A team with this ID already exists.");
                return;
            }

            string newLine = $"{tbID.Text}|{tbName.Text}|{tbCoef.Text}";
            lines.Add(newLine);
            File.WriteAllLines("source.txt", lines);

            LoadTeams();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "source.txt");

            if (string.IsNullOrWhiteSpace(tbID.Text))
            {
                MessageBox.Show("Please enter an ID to remove.");
                return;
            }

            if (!File.Exists(filePath))
            {
                MessageBox.Show("source.txt not found at:\n" + filePath);
                return;
            }

            var lines = File.ReadAllLines(filePath).ToList();
            string targetID = tbID.Text.Trim();

            bool idExists = lines.Any(line =>
            {
                var parts = line.Split('|');
                return parts.Length > 0 && parts[0] == targetID;
            });

            if (!idExists)
            {
                MessageBox.Show("No team found with that ID.");
                return;
            }

            var updatedLines = lines
                .Where(line =>
                {
                    var parts = line.Split('|');
                    return !(parts.Length > 0 && parts[0] == targetID);
                })
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .ToList();

            File.WriteAllLines(filePath, updatedLines);
            MessageBox.Show("Team removed.");

            // Optionally clear fields and reload
            tbID.Clear();
            tbName.Clear();
            tbCoef.Clear();

            // Reload ListView
            btnLoad.PerformClick(); // Simulate clicking the Load button
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            listViewTeams.Items.Clear();

            string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "source.txt");

            if (!File.Exists(filePath))
            {
                MessageBox.Show("source.txt not found at:\n" + filePath);
                return;
            }

            var lines = File.ReadAllLines(filePath);

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split('|');
                if (parts.Length != 3)
                {
                    MessageBox.Show("Invalid line format:\n" + line);
                    continue;
                }

                var item = new ListViewItem(parts);
                listViewTeams.Items.Add(item);
            }
        }

    }
}
