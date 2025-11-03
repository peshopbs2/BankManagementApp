using BankManagementApp.Data.Enums;

namespace BankManagementApp.Data.Entities
{
    public class BankAccount : BaseEntity
    {
        public decimal Balance { get; set; }
        public Currency Currency { get; set; }

        public override string ToString()
        {
            return $"{Id.ToString()} {Balance:F2} {Currency.ToString()}";
        }
    }
}
