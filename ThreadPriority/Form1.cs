using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ThreadPriority
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            label1.Text = "-Thread Starts-";

            Thread threadA = new Thread(MyThreadClass.Thread1)
            {
                Name = "Thread A",
                Priority = System.Threading.ThreadPriority.Highest
            };

            Thread threadB = new Thread(MyThreadClass.Thread2)
            {
                Name = "Thread B",
                Priority = System.Threading.ThreadPriority.Normal
            };

            Thread threadC = new Thread(MyThreadClass.Thread2)
            {
                Name = "Thread C",
                Priority = System.Threading.ThreadPriority.AboveNormal
            };

            Thread threadD = new Thread(MyThreadClass.Thread2)
            {
                Name = "Thread D",
                Priority = System.Threading.ThreadPriority.BelowNormal
            };

            threadA.Start();
            threadB.Start();
            threadC.Start();
            threadD.Start();

            threadA.Join();
            threadB.Join();
            threadC.Join();
            threadD.Join();

            label1.Text = "-End of Thread-";
        }
    }
}
