
namespace User_Permissions_Manager
{
    public class CompnayUser : User

    {
        public string UnifiedNumber { get; set; }
        public DateTime ExpirDate { get; set; }

        public bool IsExpired
        {
            get
            {
                if (ExpirDate >= DateTime.Today)

                    return true;
                else
                {
                    return false;
                }
            }
        }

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
            return $"{base.ShowInfo()} UnifiedNumber:{UnifiedNumber} , ExpirDate:{ExpirDate} ";

        }


    }
}
