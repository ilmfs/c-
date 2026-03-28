using System;

namespace z3
{
    abstract class MusicAlbum
    {
        public string Title;
        public string Artist;
        public int ReleaseYear;
        public int TrackCount;
        public MusicAlbum(string title, string artist, int year, int tracks)
        {
            Title = title;
            Artist = artist;
            ReleaseYear = year;
            TrackCount = tracks;
        }
        public abstract void PrintInfo();
    }
    sealed class RockAlbum : MusicAlbum
    {
        public RockAlbum(string title, string artist, int year, int tracks)
            : base(title, artist, year, tracks) { }
        public override void PrintInfo()
        {
            Console.WriteLine($"[Rock] {Title} — {Artist}, {ReleaseYear}, треков: {TrackCount}");
        }
    }
    sealed class PopAlbum : MusicAlbum
    {
        public PopAlbum(string title, string artist, int year, int tracks)
            : base(title, artist, year, tracks) { }
        public override void PrintInfo()
        {
            Console.WriteLine($"[Pop] {Title} — {Artist}, {ReleaseYear}, треков: {TrackCount}");
        }
    }
    class MusicLibrary
    {
        public MusicAlbum[] Albums;
        public MusicLibrary(MusicAlbum[] albums)
        {
            Albums = albums;
        }
        public MusicAlbum GetNewestAlbum()
        {
            MusicAlbum newest = Albums[0];
            for (int i = 1; i < Albums.Length; i++)
            {
                if (Albums[i].ReleaseYear > newest.ReleaseYear)
                {
                    newest = Albums[i];
                }
            }
            return newest;
        }
        public MusicAlbum[] GetAlbumsByArtist(string artist)
        {
            int count = 0;
            for (int i = 0; i < Albums.Length; i++)
            {
                if (Albums[i].Artist == artist)
                    count++;
            }
            MusicAlbum[] result = new MusicAlbum[count];
            int index = 0;
            for (int i = 0; i < Albums.Length; i++)
            {
                if (Albums[i].Artist == artist)
                {
                    result[index] = Albums[i];
                    index++;
                }
            }
            return result;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            MusicAlbum[] list =
            {
                new PopAlbum("Ruby", "Jennie", 2024, 8),
                new PopAlbum("Chromatica", "Lady Gaga", 2020, 16),          
                new PopAlbum("Dangerous Woman", "Ariana Grande", 2016, 15), 
                new PopAlbum("Born to Die", "Lana Del Rey", 2012, 12)
            };
            MusicLibrary lib = new MusicLibrary(list);
            Console.WriteLine("самый новый альбом:");
            lib.GetNewestAlbum().PrintInfo();
            Console.WriteLine("\nальбомы Jennie:");
            MusicAlbum[] lp = lib.GetAlbumsByArtist("Jennie");
            for (int i = 0; i < lp.Length; i++)
            {
                lp[i].PrintInfo();
            }
        }
    }
}
