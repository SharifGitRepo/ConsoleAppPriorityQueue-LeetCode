using System;
using System.Threading;

public class Class1
{
	public static void PrintSample()
	{
		for(int i=0;i<5;i++)
		{
			Console.WrireLine("Worker Thread ", i);
		}
	}
	public static void Main(string[] args)
	{
		Thread thread=new Thread(PrintSample)
			thread.Start();
		for(int i=0;i<5;i++)
		{
			Console.WriteLine("Main Thread ", i);
		}
		Console.ReadLine();
	}
}
