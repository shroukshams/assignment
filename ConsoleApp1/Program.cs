using Microsoft.EntityFrameworkCore;

namespace G_NET_9_EF01
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region
           using (var context = new ApplicationDbContext())
            {
                context.Database.EnsureCreated();
                context.SaveChanges();
            }


            #endregion


            #region
            #endregion
           #region
            #endregion




            #region
            #endregion

        }
    }
}
