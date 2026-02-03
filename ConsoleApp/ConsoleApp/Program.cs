using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace DivisionClient
{
    class Program
    {
        static async Task Main(string[] args)
        {
         
          

            using (var client = new HttpClient())
            {
                string baseUrl = "http://localhost:7040"; 
                client.BaseAddress = new Uri(baseUrl);

                bool exit = false;

                while (!exit)
                {
                  
                    Console.WriteLine("1. Выполнить деление (метод divide)");
                   

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            await PerformDivision(client);
                            break;
                        case "2":
                            await TestCalculateMethod(client);
                            break;
                        case "3":
                            await CheckApiStatus(client);
                            break;
                        case "4":
                            exit = true;
                            Console.WriteLine("Завершение работы...");
                            break;
                        default:
                            Console.WriteLine(" Неверный выбор. Попробуйте снова.");
                            break;
                    }
                }
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static async Task PerformDivision(HttpClient client)
        {


            try
            {
                // Ввод данных
                Console.Write("Введите делимое: ");
                if (!double.TryParse(Console.ReadLine(), out double dividend))
                {
                    Console.WriteLine(" Ошибка: неверный формат делимого");
                    return;
                }

                Console.Write("Введите делитель: ");
                if (!double.TryParse(Console.ReadLine(), out double divisor))
                {
                    Console.WriteLine("Ошибка: неверный формат делителя");
                    return;
                }

                string jsonData = $"{{\"A\": {dividend}, \"B\": {divisor}}}";
                var content = new StringContent(jsonData, Encoding.UTF8, "swagger/json");

                Console.WriteLine($"\nОтправка запроса на {client.BaseAddress}swagger/v1/swagger");
                Console.WriteLine($"Данные: {jsonData}");
 
                var response = await client.PostAsync("swagger/v1/swagger", content);

                Console.WriteLine($" Получен ответ: {response.StatusCode}");

          
                var responseContent = await response.Content.ReadAsStringAsync();

                Console.WriteLine($"\nОтвет сервера: {responseContent}");

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"\nУСПЕХ!");
                    Console.WriteLine($"Результат: {dividend} / {divisor} = {responseContent}");
                }
                else
                {
                    Console.WriteLine($"\n ОШИБКА!");
                    Console.WriteLine($"Сообщение: {responseContent}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n Исключение: {ex.Message}");
                Console.WriteLine("Проверьте, запущен ли Web API и правильный ли адрес.");
            }
        }

        static async Task TestCalculateMethod(HttpClient client)
        {
         

            Console.WriteLine("Метод calculate выполняет деление (вариант 3)\n");

            
            Console.WriteLine("Тест 1: 10 / 2 = 5");
            await SendCalculateRequest(client, 10, 2);

            Console.WriteLine("\nТест 2: 7 / 3 ≈ 2.333...");
            await SendCalculateRequest(client, 7, 3);

            Console.WriteLine("\nТест 3: 10 / 0 (деление на ноль)");
            await SendCalculateRequest(client, 10, 0);

            Console.WriteLine("\n=== ИНТЕРАКТИВНЫЙ ТЕСТ ===");

            while (true)
            {
                Console.Write("\nВведите делимое (или 'стоп' для выхода): ");
                string inputA = Console.ReadLine();

                if (inputA?.ToLower() == "стоп")
                    break;

                if (!double.TryParse(inputA, out double dividend))
                {
                    Console.WriteLine(" Неверный формат числа");
                    continue;
                }

                Console.Write("Введите делитель: ");
                if (!double.TryParse(Console.ReadLine(), out double divisor))
                {
                    Console.WriteLine(" Неверный формат числа");
                    continue;
                }

                await SendCalculateRequest(client, dividend, divisor);
            }
        }

        static async Task SendCalculateRequest(HttpClient client, double a, double b)
        {
            try
            {
          
                string jsonData = $"{{\"A\": {a}, \"B\": {b}}}";
                var content = new StringContent(jsonData, Encoding.UTF8, "swagger/json");

                Console.WriteLine($"\nОтправка запроса на {client.BaseAddress}swagger/v1/swagger/json");
                Console.WriteLine($"Данные: {jsonData}");

                var response = await client.PostAsync("swagger/v1/swagger/json", content);
                var resultText = await response.Content.ReadAsStringAsync();

                Console.WriteLine($"Ответ: {resultText}");

                if (response.IsSuccessStatusCode)
                {
                    double result = double.Parse(resultText);
                    Console.WriteLine($" {a} / {b} = {result}");
                }
                else
                {
                    Console.WriteLine($" Ошибка: {resultText}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Исключение: {ex.Message}");
            }
        }

        static async Task CheckApiStatus(HttpClient client)
        {
            Console.WriteLine("\n=== ПРОВЕРКА СТАТУСА API ===\n");

            try
            {
                Console.WriteLine($"Запрос статуса с {client.BaseAddress}swagger/v1/swagger");

                var response = await client.GetAsync("swagger/v1/swagger");
                var status = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($" API работает: {status}");
                }
                else
                {
                    Console.WriteLine($" API недоступен: {response.StatusCode}");
                    Console.WriteLine($"Сообщение: {status}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($" Ошибка подключения: {ex.Message}");
                Console.WriteLine("\nСоветы по устранению:");
                Console.WriteLine("1. Убедитесь, что Web API запущен");
                Console.WriteLine("2. Проверьте адрес (возможно использует другой порт)");
                Console.WriteLine("3. Попробуйте использовать http вместо https");
            }
        }
    }
}