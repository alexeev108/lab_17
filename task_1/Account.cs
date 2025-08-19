using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_1
{
    class Account <T>
    {
        public T Account_code { get; set; }
        public double Balance { get; set; }
        public string User_name { get; set; }

        //public Account(T account_code, double balance, string user_name)
        //{
        //    Account_code = account_code;
        //    Balance = balance;
        //    User_name = user_name;
        //}
        public string GetInfo()
        {
            return $"{Account_code}, {Balance}, {User_name}";
        }
        public void Input()
        {
            Console.WriteLine("Введите номер счета");
            string stringNum = Console.ReadLine();
            Account_code = (T)Convert.ChangeType(stringNum, typeof(T));
            Console.WriteLine("Введите баланс счета");
            Balance = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Введите ФИО");
            User_name = Console.ReadLine();
        }
    }
}
