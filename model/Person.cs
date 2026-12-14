

namespace FoodExpress.Model
{
    public abstract class Person
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }

        protected Person(string firstName, string lastName, string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                throw new ArgumentException("Phone cannot be blank.");

            FirstName = firstName;
            LastName = lastName;
            Phone = phone;
        }

        public string GetFullName()
        {
            return $"{FirstName} {LastName}";
        }

        public abstract string GetRole();
    }
}
