using System;

namespace CreditCardApp
{
    public class CreditCard
    {
        public string CardNumber { get; private set; }
        public string OwnerName { get; private set; }
        public string ExpiryDate { get; private set; }
        public string Pin { get; private set; }
        public decimal CreditLimit { get; private set; }
        public decimal Balance { get; private set; }
        public decimal TargetAmount { get; set; }


        public Action<decimal> OnRefill;
        public Action<decimal> OnWithdraw;
        public Action OnCreditUsed;
        public Action<decimal> OnTargetAmountReached;
        public Action OnPinChanged;

        public CreditCard(string cardNumber, string ownerName, string expiryDate, string pin, decimal creditLimit, decimal initialBalance, decimal targetAmount = 10000)
        {
            CardNumber = cardNumber;
            OwnerName = ownerName;
            ExpiryDate = expiryDate;
            Pin = pin;
            CreditLimit = creditLimit;
            Balance = initialBalance;
            TargetAmount = targetAmount;
        }

        public void Refill(decimal amount)
        {
            Balance += amount;

            OnRefill?.Invoke(amount);

            if (Balance >= TargetAmount)
            {
                OnTargetAmountReached?.Invoke(Balance);
            }
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0) return;
            bool absoluteCreditBefore = Balance < 0;

            Balance -= amount;
            OnWithdraw?.Invoke(amount);

            if (!absoluteCreditBefore && Balance < 0)
            {
                OnCreditUsed?.Invoke();
            }
        }

        public void ChangePin(string oldPin, string newPin)
        {
            if (Pin == oldPin && newPin.Length == 4)
            {
                Pin = newPin;
                OnPinChanged?.Invoke();
            }
        }
    }
}