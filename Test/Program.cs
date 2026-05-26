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

	internal class Parrot
	{
		public string Name { get; set; }
		public int Age { get; set; }
		public int Happiness { get; private set; }

		public Parrot(string name, int age)
		{
			Name = name;
			Age = age;
			Happiness = 50;
		}

		public void Speak(string phrase)
		{
			Console.WriteLine($"{Name} zegt: '{phrase}'");
			Happiness = Math.Min(100, Happiness + 10);
			Console.WriteLine($"{Name} is nu happiness {Happiness}.");
		}

		public void Eat(string food)
		{
			Console.WriteLine($"{Name} eet {food}.");
			Happiness = Math.Min(100, Happiness + 5);
		}

		public void Info()
		{
			Console.WriteLine($"{Name}, leeftijd {Age}, happiness {Happiness}");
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
			var pino = new Parrot("Pino", 2);
			pino.Info();
			pino.Speak("Hallo!");
			pino.Eat("zaden");
			pino.Speak("Tot ziens!");

			Console.WriteLine("Druk op Enter om af te sluiten...");
			Console.ReadLine();
		}
	}
}

