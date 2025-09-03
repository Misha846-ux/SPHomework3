using System;
using System.Threading;
using System.Diagnostics;

namespace SPHomework
{
    internal class Program
    {
        private static int variable;
        private static object locker = new object();
        private static void Thread1()
        {
            for(int i = 0; i <= 20; i++)
            {
                if(i % 2 == 0)
                {
                    Console.WriteLine(i);
                }
            }
        }
        private static void Thread2()
        {
            for (int i = 0;i <= 20; i++)
            {
                if( i % 2 != 0)
                {
                    Console.WriteLine(i);
                }
            }
        }

        private static void LoadingImmitation()
        {
            for( int i = 0; i < 20; i++)
            {
                Console.WriteLine('.');
                Thread.Sleep(500);
            }
        }

        public static void AddOneToVariable()
        {
            for(int i = 0; i < 1000; i++)
            {
                Program.variable++;
            }
            Console.WriteLine(Program.variable);
        }
        public static void AddOneToVariableWhithLocker()
        {
            lock(Program.locker){
                for (int i = 0; i < 1000; i++)
                {
                    Program.variable++;
                }
                Console.WriteLine(Program.variable);
            }
        }
        static void Main(string[] args)
        {
            //exercises 1
            {
                Thread thread1 = new Thread(Thread1);
                Thread thread2 = new Thread(Thread2);
                thread1.Start();
                thread2.Start();
            }

            //exercises 2
            {
                Thread loading = new Thread(LoadingImmitation);
                loading.Start();
                while (loading.IsAlive)
                {
                    Console.WriteLine("Main working....");
                    Thread.Sleep(1000);
                }
            }

            //exercises 3
            {
                Thread thread1 = new Thread(AddOneToVariable);
                Thread thread2 = new Thread(AddOneToVariable);
                thread1.Start();
                thread2.Start();
                Console.WriteLine(Program.variable);
                Program.variable = 0;
                Thread thread3 = new Thread(AddOneToVariableWhithLocker);
                Thread thread4 = new Thread(AddOneToVariableWhithLocker);
                thread3.Start();
                thread4.Start();
                Console.WriteLine(Program.variable);
            }

            //exercises 4
            {
                

            }
        }
    }
}
