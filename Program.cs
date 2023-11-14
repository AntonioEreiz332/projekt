using projekt;

Console.WriteLine("Kreiranje zaposlenika");
Console.WriteLine("--------------------\n");

Employee marko = new Employee("Marko", "Markovic", "mmarkovic@gmail.com", new DateTime(1979, 1, 16), 25);

marko.DisplayEmployeeDetails();

marko.PerformWork();
marko.PerformWork();
marko.PerformWork(5);
marko.PerformWork();

double receivedWageMarko = marko.ReceiveWage(true);
Console.WriteLine($"Isplacena placa: {receivedWageMarko}");

marko.firstName = "Filip";
marko.hourlyRate = 10;

marko.DisplayEmployeeDetails();
marko.PerformWork();
marko.PerformWork(12);
marko.PerformWork();
marko.PerformWork();