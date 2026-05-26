using System;

namespace Test
{
	internal class Panda
	{
		public string Name { get; set; }
		public int Age { get; set; }
		public int Hunger { get; private set; }

		public Panda(string name, int age)
		{
			Name = name;
			Age = age;
			Hunger = 50;
		}

		public void Eat(string food)
		{
			Console.WriteLine($"{Name} eet {food}.");
			Hunger = Math.Max(0, Hunger - 20);
			Console.WriteLine($"{Name} heeft nu honger {Hunger}.");
		}

		public void Info()
		{
			Console.WriteLine($"{Name}, leeftijd {Age}, honger {Hunger}");
		}
	}

	internal class Program
	{
		static void Main(string[] args)
		{
			var jefke = new Panda("Jefke", 3);
			jefke.Info();
			jefke.Eat("bamboe");
			jefke.Eat("bamboe");
			jefke.Info();
			Console.WriteLine("Druk op Enter om af te sluiten...");
			Console.ReadLine();
		}
	}
}

