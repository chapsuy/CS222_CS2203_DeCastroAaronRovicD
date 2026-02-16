using System;

   Pentagon p1=new Pentagon(5);
   Console.WriteLine("Pentagon p1");
   Console.WriteLine("---------------");
   p1.Display();
  


public class Pentagon
{
    
   private double side;
    
    public Pentagon() {
       this.side=0;
        
    }
     public Pentagon(double side) 
     {
       this.side=side;
        
    }
  public double GetPerimeter()
    {
        return 5*side;
    }
   public double GetArea()
    {
       return (0.5*(50*(side*side)))/4   ;
    }
    
   public void Display()
    {
      Console.WriteLine($"Side length: {side}");
      Console.WriteLine($"Perimeter: {GetPerimeter():F3} ");
      Console.WriteLine($"Area:{GetArea():F3} ");
    }
    
}
 
 



