using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Contracts;
using System.Text;

namespace AdvCSConsole.Threads_Tasks
{
    internal class ThreadTaskTest
    {
        public string FetchData(string source)
        {
            Console.WriteLine(source + " Running on Thread ID: " + Thread.CurrentThread.ManagedThreadId);

            // Blocks this OS thread for 2 seconds
            Thread.Sleep(100);

            Console.WriteLine(source + " Resumed on Thread ID: " + Thread.CurrentThread.ManagedThreadId);
            return source + " is Done";
        }
        public async Task<string> FetchDataAsync(string source)
        {
            Console.WriteLine(source + " Running on Thread ID: " + Thread.CurrentThread.ManagedThreadId);

            // Releases the thread back to the ThreadPool during the 2-second wait
            await Task.Delay(100);

            Console.WriteLine(source + " Resumed on Thread ID: " + Thread.CurrentThread.ManagedThreadId);
            return source + " is Done";
        }
        public void TestThread()
        {
            var sw = Stopwatch.StartNew();
            string result = "";

            // Creates 2 dedicated OS threads
            for(int i=1; i<=50; i++)
            {
                Thread t = new Thread(() => { result += "\n" + FetchData("Service " + i);});
                t.Start();
                t.Join();
            }
            //Console.WriteLine(result);
        }
        public async Task TestTask()
        {
            var sw = Stopwatch.StartNew();
            string result = "";
            // Starts both asynchronous operations concurrently
            for(int i=1; i<=50; i++)
            {
                Task<string> task = FetchDataAsync("Service " + i);
                result += "\n " + task.Result;
            }
            //Console.WriteLine(result);
        }

        public async Task ProcessOrder()
        {
            Console.WriteLine("You Order saved.");

            //Safe Fire-and-Forget using discard (_) and internal exception handling
            _ = SendReceiptEmailAsync("ramshankar4java@gmail.com","Item purchase receipt","Your item purchased successfully.");
           //string result = await SendReceiptEmailAsync("ramshankar4java@gmail.com", "Item purchase receipt", "Your item purchased successfully.");
           //
           //Console.WriteLine(result);

            Console.WriteLine("Your purchase process is completed. Details are sent to your mail id.");
            Console.WriteLine("Thank you for your purchase. Hope you enjoy our product");
        }

        private async Task<string> SendReceiptEmailAsync(string toAddress, string subject, string message)
        {
            string result = "";
            try
            {
                await Task.Delay(10000); // Simulate sending email
                Console.WriteLine("Order details Email sent to " + toAddress);
                result = "Order details mailed successfully..";
                
            }
            catch (Exception ex)
            {
                // Crucial: Log the error here, because no caller is awaiting this task!
                Console.WriteLine("Failed to send Email. Internal server error :: " + ex.Message);
            }
            return result;
        }

    }
}
