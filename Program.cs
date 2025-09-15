using System;
using System.Collections.Generic;
using System.Linq;




class Program
{
	static void Main()
	{

		var students = new List<Student>
		{
			new Student { Id = 1, Name = "An", Age = 16 },
			new Student { Id = 2, Name = "Binh", Age = 18 },
			new Student { Id = 3, Name = "Cuong", Age = 14 },
			new Student { Id = 4, Name = "Anh", Age = 17 },
			new Student { Id = 5, Name = "Duc", Age = 19 }
		};

		Console.WriteLine("a. Danh sach toan bo hoc sinh:");
		foreach (var s in students)
			Console.WriteLine($"Id: {s.Id}, Ten: {s.Name}, Tuoi: {s.Age}");


		Console.WriteLine("\nb. Hoc sinh có tuoi tu 15 den 18:");
		var age1518 = students.Where(s => s.Age >= 15 && s.Age <= 18);
		foreach (var s in age1518)
			Console.WriteLine($"Id: {s.Id}, Ten: {s.Name}, Tuoi: {s.Age}");

		Console.WriteLine("\nc. Hoc sinh co ten bat dau bang chu 'A':");
		var nameA = students.Where(s => s.Name.StartsWith("A", StringComparison.OrdinalIgnoreCase));
		foreach (var s in nameA)
			Console.WriteLine($"Id: {s.Id}, Ten: {s.Name}, Tuoi: {s.Age}");

		var totalAge = students.Sum(s => s.Age);
		Console.WriteLine($"\nd. Tong tuoi cua cac hoc sinh: {totalAge}");

		var maxAge = students.Max(s => s.Age);
		var oldest = students.Where(s => s.Age == maxAge);
		Console.WriteLine("\ne. Hoc sinh có tuoi lon nhat:");
		foreach (var s in oldest)
			Console.WriteLine($"Id: {s.Id}, Ten: {s.Name}, Tuoi: {s.Age}");

		Console.WriteLine("\nf. Danh sach hoc sinh theo tuoi tong dan:");
		var sorted = students.OrderBy(s => s.Age);
		foreach (var s in sorted)
			Console.WriteLine($"Id: {s.Id}, Ten: {s.Name}, Tuoi: {s.Age}");
	}
}