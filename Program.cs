using System;

class SayaMusicTrack
{
    Random random = new Random();
    private int id;
    public string title;
    private int playCount;

    public SayaMusicTrack(string title)
    {
        string placeholder = id.ToString();
        for (int i = 0; i < 5; i++)
        {
            placeholder += random.Next(10);
        }
        this.id = int.Parse(placeholder);
        this.title = title;
        this.playCount = 0;
    }

    public void IncreasePlayCount(int count)
    {
        playCount += count;
    }

    public void PrintTrackDetails()
    {
        Console.WriteLine("Track ID: " + this.id);
        Console.WriteLine("Track judul: " + this.title);
        Console.WriteLine("Track Play Count: " + this.playCount);
    }

    public int GetPlayCount()
    {
        return this.playCount;
    }
}



class SayaMusicUser
{
    Random random = new Random();
    private int id;
    public string username;
    private List<SayaMusicTrack> uploadedTracks;

    public SayaMusicUser(string username)
    {
        string placeholder = id.ToString();
        for (int i = 0; i < 5; i++)
        {
            placeholder += random.Next(10);
        }
        this.id = int.Parse(placeholder);
        this.username = username;
        this.uploadedTracks = new List<SayaMusicTrack>();
    }

    public int GetTotalPlayCount()
    {
        int total = 0;
        foreach (var item in uploadedTracks)
        {
            total += item.GetPlayCount();
        }

        return total;
    }

    public void AddTrack(SayaMusicTrack track)
    {
        uploadedTracks.Add(track);
    }

    public void PrintAllTracks()
    {
        Console.WriteLine("---DETAIL TRACKS---");
        Console.WriteLine($"User: " + username);
        Console.WriteLine();
        foreach (var item in uploadedTracks)
        {
            item.PrintTrackDetails();
            Console.WriteLine();
        }
    }
}

public class Program
{
    public static void Main(string[] args)
    {
        SayaMusicTrack track1 = new SayaMusicTrack("Less Than Zero");
        track1.IncreasePlayCount(432000);

        SayaMusicTrack track2 = new SayaMusicTrack("These Walls");
        track2.IncreasePlayCount(10430);

        SayaMusicTrack track3 = new SayaMusicTrack("a lot");
        track3.IncreasePlayCount(3424);

        SayaMusicTrack track4 = new SayaMusicTrack("Runnin");
        track4.IncreasePlayCount(84329);

        SayaMusicTrack track5 = new SayaMusicTrack("Homecoming");
        track5.IncreasePlayCount(4343);

        SayaMusicTrack track6 = new SayaMusicTrack("Timeless");
        track6.IncreasePlayCount(432000);

        SayaMusicTrack track7 = new SayaMusicTrack("maad city");
        track7.IncreasePlayCount(10430);

        SayaMusicTrack track8 = new SayaMusicTrack("redrum");
        track8.IncreasePlayCount(3424);

        SayaMusicTrack track9 = new SayaMusicTrack("Telekenisis");
        track9.IncreasePlayCount(84329);

        SayaMusicTrack track10 = new SayaMusicTrack("samuari.");
        track10.IncreasePlayCount(4343);

        SayaMusicUser user1 = new SayaMusicUser("Syd");
        user1.AddTrack(track1);
        user1.AddTrack(track2);
        user1.AddTrack(track3);
        user1.AddTrack(track4);
        user1.AddTrack(track5);
        user1.AddTrack(track6);
        user1.AddTrack(track7);
        user1.AddTrack(track8);
        user1.AddTrack(track9);
        user1.AddTrack(track10);

        user1.PrintAllTracks();
    }
}