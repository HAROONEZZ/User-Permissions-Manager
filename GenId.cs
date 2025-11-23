

using System.Security.Principal;

namespace User_Permissions_Manager
{
 public static class helper
    {
        public static int Id { get; set; } = 1000;
       public static int GenId ()
        {  return Id ++; }
       
    }
}
