namespace CustomerMaintenance
{
    public class CustomerList : List<Customer>
    {
        public CustomerList() : base() { }

        public delegate void ChangeHandler(CustomerList customers);
        public event ChangeHandler Changed = null!;

        public new Customer this[int i]
        {
            get => base[i];
            set
            {
                base[i] = value;
                Changed?.Invoke(this);
            }
        }

        public void Fill()
        {
            var list = CustomerDB.GetCustomers();
            base.Clear();
            if (list != null)
                base.AddRange(list);
            Changed?.Invoke(this);
        }

        public void Save() => CustomerDB.SaveCustomers(this);

        public new void Add(Customer customer)
        {
            base.Add(customer);
            Changed?.Invoke(this);
        }

        public new void Remove(Customer customer)
        {
            base.Remove(customer);
            Changed?.Invoke(this);
        }

        public static CustomerList operator + (CustomerList list, Customer c)
        {
            list.Add(c);
            return list;
        }

        public static CustomerList operator - (CustomerList list, Customer c)
        {
            list.Remove(c);
            return list;
        }
    }
}
