using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            

            try
            {
                string[] mas = File.ReadAllLines("file.txt");
                User[] users1 = new User[mas.Length];
                for (int i = 0; i < mas.Length; i++)
                {
                    string[] line = mas[i].Split(' ');
                    users1[i] = new User(line[0], line[1], line[2], int.Parse(line[3]), int.Parse(line[4]));
                }
                var users2 = users1.Where(u => u.Age < 40).ToArray();
                Console.WriteLine("Пользователи младше 40:");
                foreach (User user in users2)
                {
                    Console.WriteLine(user.Info());
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Файл не найден");
            }

            
        }
    }
}
