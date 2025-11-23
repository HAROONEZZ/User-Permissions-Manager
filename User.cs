

namespace User_Permissions_Manager
{
    public class User
    {
        public int Id { get; set; }
        private string _Name { get; set; }
        public string Name
        {
            get
            {
                return _Name;
            }
            set
            {

                if (string.IsNullOrEmpty(value))
                {
                    throw new ArgumentNullException("Name cannot be null or empty.");
                }
                else if (value.Length >= 20)

                {


                    throw new Exception("Name must be liss from 20 char");
                }

            }
        }












        private string _PhoneNumber { get; set; }
        public string PhoneNumber
        {

            get
            {
                return _PhoneNumber;
            }
            set
            {

                if (value.Length == 10)
                {
                    _PhoneNumber = value;
                }
                else
                {
                    throw new ArgumentException("Phone number must be from 10 numper");
                }

            }
        }

        private string _Email { get; set; }
        public string Email
        {
            get
            {
                return _Email;
            }
            set
            {
                if (value.Contains("@") && value.Contains("."))
                {
                    _Email = value;
                }

                else
                {
                    throw new Exception("invalid email");

                }

            }
        }
        public List<Permissions> Permission { get; set; }


        public virtual void AddPermission(Permissions permission)
        {

            Permission.Add(permission);
        }
        public virtual void RemovePermission(Permissions permission)
        {
            Permission.Remove(permission);

        }

        public virtual string ShowInfo()

        {
            return $"Id: {Id} ,Name:{Name}, Email:{Email},PhoneNumber:{PhoneNumber} ,Permission {Permission} ";

        }
    }
}
