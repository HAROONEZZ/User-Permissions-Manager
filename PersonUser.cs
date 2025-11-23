namespace User_Permissions_Manager
{
    public class PersonUser: User
    {
        private DateTime _BirthDate { get; set; }
        public DateTime BirthDate
        {
            get
            {
                return _BirthDate;
            }
            set
            {

                if (value < DateTime.Now)
                {

                    _BirthDate = value;



                }
                else if (value.Year > 1900)
                {
                    _BirthDate = value;
                }
                else if (value == null)
                {
                    throw new ArgumentNullException("Birth date cannot be null.");
                }
                else

                {
                    throw new Exception("Birth date cannot be before (1900) and in the future");
                }
            }


        }





        private int _Age { get; set; }
        public int Age
        {

            get
            {
                int _Age = DateTime.Now.Year - _BirthDate.Year;
                return _Age;
            }
        }


        public enum Status { get, set,}

        public override void AddPermission(Permissions permission)
        {
            Permission.Add(permission);

        }
        public override void RemovePermission(Permissions permission)
        {
            Permission.Remove(permission);

        }
        public override string ShowInfo()

        {
            return $"{base.ShowInfo()}BirthDate:{BirthDate} , Age:{Age} ";

        }

    }

}

