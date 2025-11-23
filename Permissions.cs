
namespace User_Permissions_Manager
{
    public class Permissions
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

        private bool _IsHold { get; set; } = false;
       public bool SetIsHold(bool value)
        {
            if (true)
            {
                return true;
            }
            else
            {
                return false;
            }

        }
        public virtual string ShowInfo()

        {
            return $"Id: {Id} ,Name:{Name}, SetIsHold:{SetIsHold} ";

        }

    }
}
