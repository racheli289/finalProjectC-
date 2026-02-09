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
        public AddVolanteer()
        {
            InitializeComponent();
            //txtPassword.Password = "1234";
            //txtUsername.Text = "Daniel Cohen";
            txtFullName.Text = "henny";
            txtTz.Text = "321456988";
            txtPhoneNumber.Text = "0504124556";
            txtEmail.Text = "h@gmail.com";
            txtPassword.Text = "12356";
            txtAddres.Text = "bnei Brak";
           
            //comDT.Items.Add(Distance_type.AirDistance);
            //txtRole.Items.Add(RoleType.Volunteer);
            comDT.ItemsSource = Enum.GetValues(typeof(Distance_type));
            txtRole.ItemsSource = Enum.GetValues(typeof(RoleType));

            comDT.SelectedIndex = 0;
            txtRole.SelectedIndex = 0;
        }
        private  async void btnSubmitVolunteer_Click(object sender, RoutedEventArgs e)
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
                   // RoleType = (RoleType)Enum.Parse(typeof(RoleType), txtRole.SelectedIndex.ToString()),
                    MaximumDistance=double.Parse( txtMaxDistance.Text),
                    //distance_Type= (Distance_type)Enum.Parse(typeof(Distance_type), comDT.SelectedIndex.ToString())
                    RoleType = (RoleType)txtRole.SelectedItem,
                    distance_Type = (Distance_type)comDT.SelectedItem
                };
               // INSERT INTO Users(FullName, Phone, Email, [Password], [Address], [Role], MaxDistance, DistanceType) VALUES('329179600', 'hh', '0504126779', 'd@gmail.com', 123, 'df', 'Volunteer', 100, 1)
                VolunteerBL bl = new VolunteerBL();
                bool isAdded = await bl.AddVolunteer(v);

                if (isAdded) {
                    MessageBox.Show("You have registered successfully!");
                    ViewCalld viewCalld = new ViewCalld(v);
                    viewCalld.Show();
                    this.Close();
                }
                    
                else
                    MessageBox.Show("eror");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }
    }
}
