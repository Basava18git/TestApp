using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace TestApp.ViewModels
{
    internal class ViewModel
    {

        private readonly  MainWindow m ;
        public bool iscolor=true;
        public bool isClickedAgain = true;

        public ViewModel(MainWindow main)
        {
            m= main;
        }

        public void colorTrigger()
        {
            if (iscolor)
            {
                m.lstbox1.Background=new SolidColorBrush(Colors.LightBlue);
                m.lstbox1.Foreground=new SolidColorBrush(Colors.White);
                m.Background=new SolidColorBrush(Colors.DarkBlue);
                m.tglecolor.Background=new SolidColorBrush(Colors.LightBlue);
                iscolor = false;
            }
            else
            {
               m.lstbox1.Background=new SolidColorBrush(Colors.Green);
                m.lstbox1.Foreground=new SolidColorBrush(Colors.White);
                m.Background=new SolidColorBrush(Colors.LightGreen);
                m.tglecolor.Background=new SolidColorBrush(Colors.Green);
                iscolor = true;
            }
            
        }

        public void SumGenerator()
        {
            int sum = 0;
            
            m.lstbox1.Items.Clear(); // Clear previous items
            
            for (int i = 0; i < 10; i++)
            {
                m.lstbox1.Items.Add(i);
                sum += i;
            }
            m.totalsum.Text = sum.ToString();
            
            
            
        }
    }
}
