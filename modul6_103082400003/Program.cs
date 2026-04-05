namespace modul6_103082400003
{
    public class Program
    {
        static void Main(string[] args)
        {
            try
            {
                //Tes Pre-Condition
                //SayaTubeUser user = new SayaTubeUser("Muhammmad Rasyid Isnain Chandraaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa");
                // Tes overflow
                SayaTubeVideo video = new SayaTubeVideo("Review Film NARUTO");
                for (int i = 0; i < 100; i++)
                {
                    video.IncreasePlayCount(20000000);
                }
                // Post-Condition
                SayaTubeUser user = new SayaTubeUser("Chandra Rasyid");
                user.addVideo(video);
                string nama = "Chandra";

                user.addVideo(new SayaTubeVideo($"Review Film Spider-Man (2002) oleh                : {nama}"));
                user.addVideo(new SayaTubeVideo($"Review Film Spider-Man 2 (2004) oleh              : {nama}"));
                user.addVideo(new SayaTubeVideo($"Review Film Spider-Man 3 (2007) oleh              : {nama}"));
                user.addVideo(new SayaTubeVideo($"Review Film The Amazing Spider-Man (2012) oleh    : {nama}"));
                user.addVideo(new SayaTubeVideo($"Review Film The Amazing Spider-Man 2 (2014) oleh  : {nama}"));
                user.addVideo(new SayaTubeVideo($"Review Film Spider-Man: Homecoming (2017) oleh    : {nama}"));
                user.addVideo(new SayaTubeVideo($"Review Film Spider-Man: Far from Home (2019) oleh : {nama}"));
                user.addVideo(new SayaTubeVideo($"Review Film Spider-Man: No Way Home (2021) oleh   : {nama}"));
                user.addVideo(new SayaTubeVideo($"Review Film Spider-Man: Brand New Day (2026) oleh : {nama}"));
                user.addVideo(new SayaTubeVideo($"Review Film Avengers: Endgame (2019) oleh         : {nama}"));

                user.PrintAllVideoPlayCount();

            }
            catch (Exception ex) 
            {
                Console.WriteLine("Error : " + ex.Message);
            }
        }
    }
}
