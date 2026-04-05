using System;
using System.Collections.Generic;
using System.Text;

namespace modul6_103082400003
{
    public class SayaTubeVideo
    {
        private int id;
        public string title;
        public int playCount;

        public SayaTubeVideo(string title)
        {
            Random random = new Random();
            this.id = random.Next(10000, 99999);
            this.title = title;
            this.playCount = 0;
        }
        public void IncreasePlayCount()
        {
            this.playCount++;
        }
        public void PrintVideoDetails()
        {
            Console.WriteLine("ID           : " + this.id);
            Console.WriteLine("Title        : " + this.title);
            Console.WriteLine("Play Count   : " + this.playCount);
        }
    }
}
