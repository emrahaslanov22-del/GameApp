using GameApp.Entites;
using GameApp.Repositories;

namespace GameApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Agreqat functionlarin neticesi ucun data insert
            var p1 = new Player
            {
                Name = "Hakuna Matata",
                Score = 55,
                IStar = true
            };
            var p2 = new Player
            {
                Name = "Rehman Abdullayev",
                Score = 99,
                IStar = false
            };
            var p3 = new Player
            {
                Name = "Arda Turan",
                Score = 77,
                IStar = true
            };
            var p4 = new Player
            {
                Name = "Mahir Emreli",
                Score = 93,
                IStar = true
            };

            GameRepository gr = new GameRepository();
            //gr.Insert(p1);
            //gr.Insert(p2);
            //gr.Insert(p3);
            //gr.Insert(p4);
            #endregion

            #region Agregat functions
            gr.MinScore();
            gr.MaxScore();
            gr.CountPlayer();
            gr.PlayerAvg();
            #endregion


        }
    }
}
