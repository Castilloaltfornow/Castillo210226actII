using System;
using System.Collections.Generic;
class CLoans
{
    static List<int> loanlds = new List<int>();
    static List<string> borrowerNames = new List<string>();
    static List<double> amounts = new List<double>();
    static List<string> statuses = new List<string>();

    static int nextld = 1;

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("-~- Loan Management System -~-");
            Console.WriteLine("1> Add Loan");
            Console.WriteLine("2> View Loans");
            Console.WriteLine("3> Update Loan");
            Console.WriteLine("4> Delete Loan");
            Console.WriteLine("5> Check Notifications");
            Console.WriteLine("6> Exit");

            Console.Write("Choose option: ");
            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1: AddLoan(); break;
                case 2: ViewLoan(); break;
                case 3: updloan(); break;
                case 4: delloan(); break;
                case 5: checknotif(); break;
                case 6: return;
            }
        }
    }
}