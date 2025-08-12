using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestApp.Model
{
    internal class SumClickEvent
    {
        private readonly MainWindow m;
        public SumClickEvent(MainWindow main)
        {
            m = main;
        }

        
        //public void SumGenerator()
        //{
        //    int sum = 0;
        //    for (int i = 0; i < 10; i++)
        //    { 
        //        m.lstbox1.Items.Add(i);
        //        sum += i;

        //    }
        //    m.totalsum.Text= sum.ToString();
        //}
    }
}
