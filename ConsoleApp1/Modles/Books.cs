using System;
using System.Collections.Generic;
using System.Text;

namespace G_NET_9_EF01.Modles
{
    internal class Books
    {
        public string Title { get; set; }
        public  int ISBN { get; set; }
        public decimal Price { get; set; }
        public  int NUM_Pages { get; set; }
        public DateTime Publication_Date { get; set; }
         public  bool Current_Stock { get; set; }
}
}
