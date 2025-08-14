using System.Text;

namespace The_Tournament
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            Form2 editor = new Form2();
            editor.Show();
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            string sourcePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "source.txt");
            if (!File.Exists(sourcePath))
            {
                MessageBox.Show("No source.txt found!");
                return;
            }

            var lines = File.ReadAllLines(sourcePath);
            var teams = lines.Select(line =>
            {
                var parts = line.Split('|');
                return new Team
                {
                    ID = int.Parse(parts[0]),
                    Name = parts[1],
                    Coefficient = int.Parse(parts[2])
                };
            }).OrderBy(x => Guid.NewGuid()).Take(16).ToList(); // Shuffle and take 16

            string result = SimulateTournament(teams);

            // Save file
            string filename = $"tournament_{DateTime.Now:ddMMyyyy_HHmmss}.txt";
            string simsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Sims");
            Directory.CreateDirectory(simsDir);
            File.WriteAllText(Path.Combine(simsDir, filename), result);
            MessageBox.Show("Tournament generated!");
        }

        private string SimulateTournament(List<Team> teams)
        {
            StringBuilder sb = new StringBuilder();
            var roundNames = new[] { "ROUND OF 16", "QUARTER-FINALS", "SEMI-FINALS", "FINAL" };

            List<Team> currentRound = teams;

            for (int roundIndex = 0; roundIndex < roundNames.Length; roundIndex++)
            {
                string round = roundNames[roundIndex];
                bool isFinal = (round == "FINAL");

                sb.AppendLine(round);
                sb.AppendLine();

                List<Team> nextRound = new List<Team>();

                for (int i = 0; i < currentRound.Count; i += 2)
                {
                    var team1 = currentRound[i];
                    var team2 = currentRound[i + 1];

                    if (isFinal)
                    {
                        // Final is single match at neutral venue
                        SimulateLeg(team1, team2, out int team1Goals, out int team2Goals);
                        sb.AppendLine($"{team1.Name} - {team2.Name} {team1Goals}-{team2Goals}");

                        if (team1Goals == team2Goals)
                        {
                            // Extra time and penalties if needed
                            Random rnd = new Random();
                            int etTeam1 = rnd.Next(0, 2);
                            int etTeam2 = rnd.Next(0, 2);

                            if (team1Goals + etTeam1 == team2Goals + etTeam2)
                            {
                                int pkTeam1, pkTeam2;
                                SimulatePenalties(out pkTeam1, out pkTeam2);
                                sb.AppendLine($"({team1Goals + etTeam1}-{team2Goals + etTeam2} ET, {pkTeam1}-{pkTeam2} PK)");
                                nextRound.Add(pkTeam1 > pkTeam2 ? team1 : team2);
                            }
                            else
                            {
                                sb.AppendLine($"({team1Goals + etTeam1}-{team2Goals + etTeam2} ET)");
                                nextRound.Add((team1Goals + etTeam1) > (team2Goals + etTeam2) ? team1 : team2);
                            }
                        }
                        else
                        {
                            nextRound.Add(team1Goals > team2Goals ? team1 : team2);
                        }
                    }
                    else
                    {
                        // Two-legged tie for all rounds before final
                        SimulateLeg(team1, team2, out int team1HomeGoals, out int team2AwayGoals);
                        SimulateLeg(team2, team1, out int team2HomeGoals, out int team1AwayGoals);

                        sb.AppendLine($"{team1.Name} - {team2.Name} {team1HomeGoals}-{team2AwayGoals}");
                        sb.AppendLine($"{team2.Name} - {team1.Name} {team2HomeGoals}-{team1AwayGoals}");

                        int team1Aggregate = team1HomeGoals + team1AwayGoals;
                        int team2Aggregate = team2HomeGoals + team2AwayGoals;

                        if (team1Aggregate == team2Aggregate)
                        {
                            // Extra time in second leg
                            Random rnd = new Random();
                            int etTeam2 = rnd.Next(0, 2);
                            int etTeam1 = rnd.Next(0, 2);

                            if (team2HomeGoals + etTeam2 == team1AwayGoals + etTeam1)
                            {
                                int pkTeam2, pkTeam1;
                                SimulatePenalties(out pkTeam2, out pkTeam1);
                                sb.AppendLine($"({team2HomeGoals + etTeam2}-{team1AwayGoals + etTeam1} ET, {pkTeam2}-{pkTeam1} PK)");
                                nextRound.Add(pkTeam2 > pkTeam1 ? team2 : team1);
                            }
                            else
                            {
                                sb.AppendLine($"({team2HomeGoals + etTeam2}-{team1AwayGoals + etTeam1} ET)");
                                nextRound.Add((team2HomeGoals + etTeam2) > (team1AwayGoals + etTeam1) ? team2 : team1);
                            }
                        }
                        else
                        {
                            nextRound.Add(team1Aggregate > team2Aggregate ? team1 : team2);
                        }
                    }
                    sb.AppendLine(); // Single blank line
                }
                currentRound = nextRound;
            }

            sb.AppendLine($"WINNER: {currentRound[0].Name}");
            return sb.ToString();
        }

        private void SimulateLeg(Team home, Team away, out int homeGoals, out int awayGoals)
        {
            Random rnd = new Random();

            double homeFactor = home.Coefficient + 5; // Home advantage
            double awayFactor = away.Coefficient;

            double homeProb = homeFactor / (homeFactor + awayFactor);

            homeGoals = 0;
            awayGoals = 0;

            for (int i = 0; i < 5; i++) // 5 scoring opportunities
            {
                if (rnd.NextDouble() < homeProb * 0.25)
                    homeGoals++;

                if (rnd.NextDouble() < (1 - homeProb) * 0.25)
                    awayGoals++;
            }
        }

        private void SimulatePenalties(out int team1Score, out int team2Score)
        {
            Random rnd = new Random();
            team1Score = 0;
            team2Score = 0;
            int round = 1;
            bool suddenDeath = false;

            while (true)
            {
                // Simulate one penalty each
                bool team1Scores = rnd.Next(0, 100) < 75; // 75% chance to score
                bool team2Scores = rnd.Next(0, 100) < 75;

                if (team1Scores) team1Score++;
                if (team2Scores) team2Score++;

                // Check for victory conditions
                if (round >= 5 || suddenDeath)
                {
                    // After 5 rounds or in sudden death, check if one team is ahead
                    if (team1Score != team2Score)
                    {
                        // Ensure the difference is exactly 1 when going beyond 5 penalties
                        if (round > 5 && Math.Abs(team1Score - team2Score) > 1)
                        {
                            // If we somehow got here (shouldn't happen with proper logic), adjust
                            if (team1Score > team2Score) team2Score = team1Score - 1;
                            else team1Score = team2Score - 1;
                        }
                        break;
                    }
                }

                // If we reach 5-5, go to sudden death
                if (round == 5 && team1Score == team2Score)
                {
                    suddenDeath = true;
                }

                round++;
            }

            // Ensure realistic scores (e.g., can't have 6-4, max is 6-5)
            if (Math.Abs(team1Score - team2Score) > 1)
            {
                if (team1Score > team2Score) team2Score = team1Score - 1;
                else team1Score = team2Score - 1;
            }
        }

        private List<Team> LoadTeams()
        {
            string sourcePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "source.txt");
            if (!File.Exists(sourcePath)) return new List<Team>();

            return File.ReadAllLines(sourcePath)
                .Select(line => line.Split('|'))
                .Where(parts => parts.Length >= 4)
                .Select(parts => new Team
                {
                    Name = parts[1],
                })
                .ToList();
        }
    }
}
