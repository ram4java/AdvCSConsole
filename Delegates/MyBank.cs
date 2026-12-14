using System;
using System.Collections.Generic;
using System.Text;

namespace AdvCSConsole.Delegates
{
    internal class MyBank
    {
        public int accBal = 10000;
        private object locker = new object();
        bool isTxnComplete = true;

        public void Deposit(int amount)
        {
            try { 
                Monitor.Enter(locker);
                
                this.accBal += amount;
                Console.WriteLine(amount + " amount deposited successfully. Balance is: " + accBal);           
                
                Monitor.PulseAll(locker);//this will call the locker to release other waiting threads
            }
            catch (Exception) { }
            finally { if(isTxnComplete) Monitor.Exit(locker); }          
        }
        public void WithDrawCheque(int amount) {
            try
            {
                Monitor.Enter(locker);
                if (amount <= accBal)
                {
                    accBal -= amount;
                    Console.WriteLine("Cheque cleared with amount " + amount + ". Balance is: " + accBal);
                    isTxnComplete = true;
                }
                else
                {
                    Console.WriteLine("Insufficient funds. Waiting for the deposit.......");
                    Monitor.Wait(locker);//when deposit thread initiates pulse, he will be notified
                    isTxnComplete=false;
                }

                //below process is executed after the waiting thread is re-entered into monitor
                if (amount <= accBal)
                {
                    accBal -= amount;
                    Console.WriteLine("Cheque cleared with amount " + amount + ". Balance is: " + accBal);
                    isTxnComplete = true;
                }
                else
                { //bank time is over, still funds are insufficient
                    Console.WriteLine("Bank Time is over, still insufficient funds. Returning cheque, Cheque Bounced.......");
                    isTxnComplete = true;
                }

            }
            catch (Exception) { }
            finally { if (isTxnComplete) Monitor.Exit(locker); }
        }
    }
}
