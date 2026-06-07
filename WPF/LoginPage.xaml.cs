using DAL_interfaces;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Yedidim_2BL;
using YZ_Entities;
namespace WPF
{
    /// <summary>
    /// Interaction logic for LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Window
    {
        static IVolunteerDal dalVolunteer = Cash.GetVolunteerByConfig();
        VolunteerBL bl = new VolunteerBL(dalVolunteer, BlMapper.Instance);

        public LoginPage()
        {
            InitializeComponent();
            txtPassword.Password = "1234";
            txtUsername.Text = "Daniel Cohen";
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            Volunteer v = new Volunteer()
            {
                FullName = txtUsername.Text,
                Password = txtPassword.Password
            };

            Volunteer currectVolunteer = bl.Authenticate(v);

            if (v.FullName == "Manager" && v.Password == "123")
            {
                MessageBox.Show($"Welcome Manager!");
                CreateNewCall createNewCall = new CreateNewCall();
                createNewCall.Show();
                this.Close();
                return;
            }

            if (currectVolunteer != null)
            {
                MessageBox.Show($"Welcome {currectVolunteer.FullName}!");
                ViewCalld viewCalld = new ViewCalld(v);
                viewCalld.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show($"Authentication failed!");
            }
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            AddVolanteer addVolanteer = new AddVolanteer();
            addVolanteer.Show();
            this.Close(); 
        }
    }
    }
