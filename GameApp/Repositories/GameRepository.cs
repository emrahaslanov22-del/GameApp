using Dapper;
using GameApp.Entites;
using GameApp.Infrastructure;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace GameApp.Repositories
{
    internal class GameRepository
    {
        private readonly DapperContext _context;

        public GameRepository()
        {
            _context = new DapperContext();
        }
        public void Insert(Player player)
        {
            using (var connection = _context.CreateConnection())
            {
                connection.Execute(@"INSERT INTO Players([Name],[Score],[IStar])
                                    VALUES(@PName,@PScore,@PIStar)",
                                    new { PName = player.Name, PScore = player.Score, PIStar = player.IStar });
            }
        }
        public void MinScore()
        {
            using (var connection = _context.CreateConnection())
            {
                var minScore = connection.ExecuteScalar<int>("SELECT MIN(P.[Score]) FROM Players AS P");
                Console.WriteLine($"Minumum score: {minScore}");
            }
        }

        public void MaxScore()
        {
            using (var connection = _context.CreateConnection())
            {
                var maxScore = connection.ExecuteScalar<int>("SELECT MAX(P.[Score]) FROM Players AS P");
                Console.WriteLine($"Maksimum score: {maxScore}");
            }
        }

        public void CountPlayer()
        {
            using (var connection = _context.CreateConnection())
            {
                var countPlayer = connection.ExecuteScalar<int>("SELECT COUNT(P.[Id]) FROM Players AS P");
                Console.WriteLine($"Oyuncu sayi: {countPlayer}");
            }
        }

        public void PlayerAvg()
        {
            using (var connection = _context.CreateConnection())
            {
                var playerAvg = connection.ExecuteScalar<double>("SELECT AVG(P.[Score]) FROM Players AS P");
                Console.WriteLine($"Ortalama: {playerAvg}");
            }
        }

    }
}
