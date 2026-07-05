using System;

namespace CreditCardApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            CreditCard card = new CreditCard("4441-1110-6789-0000", "Єлісей", "12/29", "1111", 10000, 5000, 7000);


            card.OnRefill += amount => Console.WriteLine($"Рахунок поповнено на: {amount} грн. Поточний баланс: {card.Balance} грн.");
            card.OnWithdraw += amount => Console.WriteLine($"Знято кошти: {amount} грн. Поточний баланс: {card.Balance} грн.");
            card.OnCreditUsed += () => Console.WriteLine("Увага! Ви почали використовувати кредитні кошти!");
            card.OnTargetAmountReached += current => Console.WriteLine($"Вітаємо! Досягнуто задану суму грошей: {current} грн.");
            card.OnPinChanged += () => Console.WriteLine("PIN змінено!");

            Console.WriteLine("--- Тестування операцій ---");

            card.Withdraw(2000);
            card.Refill(5000);
            card.Withdraw(9000);
            card.ChangePin("1111", "4444");
        }
    }
}