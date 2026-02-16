using System;
Console.Writeline("Song to add: ");
int n=int.Parse(Console.ReadLine());

for(int i=0;i<n;i++){
    Console.WriteLine($"Song #"+i);
    string Title=Console.Readline();
    
}

Song p1 = new Song("Miniskirt","A0A","3");
p1.DisplaySong();
Song p2 = new Song("Miniskirt","A0A","3");
p1.DisplaySong();
Song p3 = new Song("Miniskirt","A0A","3");
p1.DisplaySong();

public class Song
{
    string title;
    string Artist;
    string Duration;
    
   public Song ()
   { this.title="Unknown";
     this.Artist="Unknown";
     this.Duration="Unknown";
    }
    
    public Song(string title,string Artist,string Duration)
    {
        this.title=title;
        this.Artist=Artist;
        this.Duration=Duration;
    }
    public void DisplaySong(){
        Console.WriteLine($"=== || MY PLAYLIST || ===");
        Console.WriteLine($"Title                Artist           Time  ");
        
         Console.Write($"{title,0:20}");
         Console.Write($" {Artist,1:-15}");
         Console.Write($" {Duration,2:6}");
         
         Console.WriteLine($"\nTotal Duration: ");
          Console.WriteLine($"Average Duration: ");
    }
    
    
    
    
}