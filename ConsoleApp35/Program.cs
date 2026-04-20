namespace ConsoleApp35
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var context = new ShelterDbContext())
            {
                context.Database.EnsureCreated();
            }

            bool isRunning = true;
            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("=== ПРИТУЛОК ДЛЯ СОБАК ===");
                Console.WriteLine("1. Додати собаку");
                Console.WriteLine("2. Показати всіх собак");
                Console.WriteLine("3. Показати собак, що ще в притулку");
                Console.WriteLine("4. Показати собак, яких забрали");
                Console.WriteLine("5. Пошук собаки");
                Console.WriteLine("6. Оновити дані собаки (за Id)");
                Console.WriteLine("0. Вихід");
                Console.Write("\nОберіть дію: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1": AddDog(); break;
                    case "2": ShowDogs(null); break;
                    case "3": ShowDogs(false); break;
                    case "4": ShowDogs(true); break;
                    case "5": SearchDogMenu(); break;
                    case "6": UpdateDog(); break;
                    case "0": isRunning = false; break;
                    default:
                        Console.WriteLine("Невірний вибір. Натисніть Enter для продовження...");
                        Console.ReadLine();
                        break;
                }
            }
        }

        static void AddDog()
        {
            Console.Clear();
            Console.WriteLine("--- Додавання собаки ---");

            Console.Write("Клічка: ");
            string name = Console.ReadLine() ?? "Невідомо";

            Console.Write("Вік: ");
            int.TryParse(Console.ReadLine(), out int age);

            Console.Write("Порода: ");
            string breed = Console.ReadLine() ?? "Невідомо";

            using (var context = new ShelterDbContext())
            {
                var dog = new Dog { Name = name, Age = age, Breed = breed };
                context.Dogs.Add(dog);
                context.SaveChanges();
                Console.WriteLine($"\nСобаку '{name}' успішно додано! Натисніть Enter...");
            }
            Console.ReadLine();
        }

        static void ShowDogs(bool? isAdoptedFilter)
        {
            Console.Clear();
            using (var context = new ShelterDbContext())
            {
                IQueryable<Dog> query = context.Dogs;

                if (isAdoptedFilter.HasValue)
                {
                    query = query.Where(d => d.IsAdopted == isAdoptedFilter.Value);
                    Console.WriteLine(isAdoptedFilter.Value ? "--- Собаки, яких забрали ---" : "--- Собаки в притулку ---");
                }
                else
                {
                    Console.WriteLine("--- Всі собаки ---");
                }

                var dogs = query.ToList();
                PrintDogsList(dogs);
            }
            Console.ReadLine();
        }

        static void SearchDogMenu()
        {
            Console.Clear();
            Console.WriteLine("--- Пошук собаки ---");
            Console.WriteLine("1. За Клічкою");
            Console.WriteLine("2. За Id");
            Console.WriteLine("3. За Породою");
            Console.Write("Оберіть критерій пошуку: ");

            string choice = Console.ReadLine() ?? "";
            using (var context = new ShelterDbContext())
            {
                List<Dog> results = new List<Dog>();

                switch (choice)
                {
                    case "1":
                        Console.Write("Введіть клічку: ");
                        string name = Console.ReadLine() ?? "";
                        results = context.Dogs.Where(d => d.Name.ToLower().Contains(name.ToLower())).ToList();
                        break;
                    case "2":
                        Console.Write("Введіть Id: ");
                        if (int.TryParse(Console.ReadLine(), out int id))
                        {
                            var dog = context.Dogs.FirstOrDefault(d => d.Id == id);
                            if (dog != null) results.Add(dog);
                        }
                        break;
                    case "3":
                        Console.Write("Введіть породу: ");
                        string breed = Console.ReadLine() ?? "";
                        results = context.Dogs.Where(d => d.Breed.ToLower().Contains(breed.ToLower())).ToList();
                        break;
                    default:
                        Console.WriteLine("Невірний вибір.");
                        break;
                }

                Console.WriteLine("\nРезультати пошуку:");
                PrintDogsList(results);
            }
            Console.ReadLine();
        }

        static void UpdateDog()
        {
            Console.Clear();
            Console.WriteLine("--- Оновлення даних собаки ---");
            Console.Write("Введіть Id собаки: ");

            if (!int.TryParse(Console.ReadLine(), out int id)) return;

            using (var context = new ShelterDbContext())
            {
                var dog = context.Dogs.FirstOrDefault(d => d.Id == id);
                if (dog == null)
                {
                    Console.WriteLine("Собаку з таким Id не знайдено. Натисніть Enter...");
                    Console.ReadLine();
                    return;
                }

                Console.WriteLine($"Знайдено: {dog.Name} (Порода: {dog.Breed}, Вік: {dog.Age}, Забрали: {dog.IsAdopted})");
                Console.WriteLine("Введіть нові дані (залиште порожнім, щоб не змінювати):");

                Console.Write($"Нова клічка ({dog.Name}): ");
                string newName = Console.ReadLine() ?? "";
                if (!string.IsNullOrWhiteSpace(newName)) dog.Name = newName;

                Console.Write($"Новий вік ({dog.Age}): ");
                string newAgeStr = Console.ReadLine() ?? "";
                if (int.TryParse(newAgeStr, out int newAge)) dog.Age = newAge;

                Console.Write($"Нова порода ({dog.Breed}): ");
                string newBreed = Console.ReadLine() ?? "";
                if (!string.IsNullOrWhiteSpace(newBreed)) dog.Breed = newBreed;

                Console.Write($"Чи забрали собаку? (т/н) (Поточне: {(dog.IsAdopted ? "Так" : "Ні")}): ");
                string adoptedInput = Console.ReadLine()?.ToLower() ?? "";
                if (adoptedInput == "т" || adoptedInput == "так") dog.IsAdopted = true;
                else if (adoptedInput == "н" || adoptedInput == "ні") dog.IsAdopted = false;

                context.SaveChanges();
                Console.WriteLine("\nДані успішно оновлено! Натисніть Enter...");
            }
            Console.ReadLine();
        }

        static void PrintDogsList(List<Dog> dogs)
        {
            if (dogs.Count == 0)
            {
                Console.WriteLine("Список порожній.");
            }
            else
            {
                foreach (var dog in dogs)
                {
                    string status = dog.IsAdopted ? "[Забрали]" : "[У притулку]";
                    Console.WriteLine($"Id: {dog.Id,-3} | {status,-12} | Клічка: {dog.Name,-15} | Порода: {dog.Breed,-15} | Вік: {dog.Age}");
                }
            }
            Console.WriteLine("\nНатисніть Enter для повернення в меню...");
        }
    }
    }
