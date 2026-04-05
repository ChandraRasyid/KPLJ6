using System;
using System.Collections.Generic;
using System.Text;

namespace modul6_103082400003
{
    public class SayaTubeUser
    {
        private int id;
        private List<SayaTubeVideo> stv;
        public string Username;

        public SayaTubeUser(string username)
        {
            if (username == null)
            {
                throw new ArgumentNullException("Username tidak boleh kosong");
            }
            else if (username.Length > 100)
            {
                throw new ArgumentException("Maksimal panjang username 100 karakter");
            }

            this.Username = username;
            this.stv = new List<SayaTubeVideo>();

            //Random random = new Random();
            //this.id = random.Next(10000, 99999);
        }
        public int GetTotalVideoPlayCount()
        {
            int total = 0;
            foreach (var video in stv)
            {
                total += video.playCount;
            }
            return total;
        }
        public void addVideo(SayaTubeVideo video)
        {
            if (video == null)
            {
                throw new ArgumentNullException("Video tidak boleh null");
            }
            else if (video.playCount >= int.MaxValue)
            {
                throw new ArgumentException("Play count tidak boleh melebihi batas maksimal");
            }
            stv.Add(video);
        }
        public void PrintAllVideoPlayCount()
        {
            Console.WriteLine("User : " + this.Username);
            int limit = Math.Min(stv.Count, 8);

            for (int i = 0; i < stv.Count; i++)
            {
                if (i < 9)
                {
                    Console.WriteLine($"Video 0{i + 1}. Judul : {stv[i].title}");
                }
                else
                {
                Console.WriteLine($"Video {i+1}. Judul : {stv[i].title}");
                }
            }
        }
    }
}
