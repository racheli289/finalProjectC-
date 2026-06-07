using AutoMapper;
using AutoMapper;
using DAL_interfaces;
using DTO;
//using DALByADO_SQL_DB;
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
using Yedidim_2BL;
using YZ_Entities;
using YZ_Warehouse;

namespace WPF
{
    /// <summary>
    /// Interaction logic for ViewCalld.xaml
    /// </summary>
    public partial class ViewCalld : Window
    {
        static ICategoryDal dalCat = Cash.GetCategoryByConfig();
        CategoryBL categorybl = new CategoryBL(dalCat, BlMapper.Instance);
       // List<Category> categories = new List<Category>();
      //  Category category = new Category();


        static IcallDal dalCall = Cash.GetCallByConfig();

        CallBL callbl = new CallBL(dalCall, BlMapper.Instance);
        List<CallDTO> allCalls = new List<CallDTO>();
        Volunteer connectVolunteer = new Volunteer();
        List<CategoryDTO> categories = new List<CategoryDTO>();
        public ViewCalld(Volunteer v)
        {
            InitializeComponent();
            // categories = categorybl.GetAllCategories();
            connectVolunteer = v;
            lblHelloUser.Content = $"HELLO {connectVolunteer.FullName}";
            LoadCalls();
            LoadCategories();
            
        }
        //החזרת קריאות שלא משויכות למתנדב
        private void LoadCalls()
        {
            allCalls = callbl.GetAllCals();
            CallsListView.ItemsSource = allCalls;
        }
        //סינון לפי קטגוריה
        private void LoadCategories()
        {
            categories = categorybl.GetAllCategories();
            CategoriesComboBox.ItemsSource = categories.Select(x=>x.readingType.ToString());
           
        }
        private void FilterButton_Click(object sender, RoutedEventArgs e)
        {
            
                var filtered = allCalls.Where(c => c.Category != null && c.Category.IdCategory == categories[CategoriesComboBox.SelectedIndex].IdCategory).ToList();
                CallsListView.ItemsSource = filtered;
         
        }

        private void btnAddCall_Click(object sender, RoutedEventArgs e)
        {
            CallDTO? selectItem = (CallDTO?)CallsListView.SelectedItem;
            if (selectItem == null)
                return;

            bool isAdded = callbl.UpdateCall(connectVolunteer.IdVolunteer, selectItem.IdCall);
        if(isAdded)
            {
                MessageBox.Show("Adding the call was successful!");
                LoadCalls();
            }
            else
            {
                MessageBox.Show("Adding the call failed.");
            }
        }
    }
}
