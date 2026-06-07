using DAL_interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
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
using Yedidim_2BL;
using YZ_Entities;

namespace WPF
{
    /// <summary>
    /// Interaction logic for AddVolanteer.xaml
    /// </summary>
    public partial class AddVolanteer : Window
    {
        static IVolunteerDal dalVolunteer = Cash.GetVolunteerByConfig();
        VolunteerBL bl = new VolunteerBL(dalVolunteer, BlMapper.Instance);

        public AddVolanteer()
        {
            InitializeComponent();

            txtFullName.Text = "henny";
            txtTz.Text = "321456988";
            txtPhoneNumber.Text = "0504124556";
            txtEmail.Text = "h@gmail.com";
            txtPassword.Text = "12356";
            txtAddres.Text = "bnei Brak";

            comDT.ItemsSource = Enum.GetValues(typeof(Distance_type));
            txtRole.ItemsSource = Enum.GetValues(typeof(RoleType));

            comDT.SelectedIndex = 0;
            txtRole.SelectedIndex = 0;
        }

        private async void btnSubmitVolunteer_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Volunteer v = new Volunteer()
                {
                    FullName = txtFullName.Text,
                    IdentityNumber = txtTz.Text,
                    PhoneNumber = txtPhoneNumber.Text,
                    Email = txtEmail.Text,
                    Password = txtPassword.Text,
                    Adress = txtAddres.Text,
                    MaximumDistance = double.Parse(txtMaxDistance.Text),
                    RoleType = (RoleType)txtRole.SelectedItem,
                    distance_Type = (Distance_type)comDT.SelectedItem
                };

                bool isAdded = await bl.AddVolunteer(v);

                if (isAdded)
                {
                    MessageBox.Show("You have registered successfully!");
                    ViewCalld viewCalld = new ViewCalld(v);
                    viewCalld.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("eror");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
