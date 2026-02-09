using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using YZ_Entities;

namespace Yedidim_1_WPF
{
    /// <summary>
    /// Interaction logic for Login_Window.xaml
    /// </summary>
    public partial class Login_Window : Window
    {
        public Login_Window()
        {
            InitializeComponent();
        }
        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            Yedidim_2BL.VolunteerBL bl=new Yedidim_2BL.VolunteerBL();
            Volunteer v = new Volunteer()
            { FullName = txtUsername.Text, Password = txtPassword.Password };
            Volunteer currectVolunteer = bl.Authenticate(v);
            if(currectVolunteer != null)
            {
                MessageBox.Show($"Welcome {currectVolunteer.FullName}!");

            }
            else
            {
                MessageBox.Show($"Authentication failed!");
            }
        }
    }
}
