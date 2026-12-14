using System;
using System.Collections.Generic;
using System.Text;

namespace AdvCSConsole.Delegates
{
    internal class BookMyShowLib
    {
        int tickets;
        public BookMyShowLib() {
            this.tickets = 10;
        }
        public void BookTicket() {
            lock (this)
            {
                if (tickets > 0)
                {
                    Console.WriteLine("Available Tickets: " + tickets);
                    Console.WriteLine("Attempting to Book  ticket by " + Thread.CurrentThread.Name);
                    Console.WriteLine("holding the process to complete payment..");
                    Thread.Sleep(5000);
                    Console.WriteLine("Payment is successful. Proceeding to book the ticket");
                    tickets--;
                    Console.WriteLine(Thread.CurrentThread.Name + " has booked 1 ticket successfully!!");

                }
                else
                {
                    Console.WriteLine("Show is full. Please try for next show!!");
                }

            }
            
        }
    }
}
