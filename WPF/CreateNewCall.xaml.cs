using DAL_interfaces;
using DTO;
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

namespace WPF
{
    /// <summary>
    /// Interaction logic for CreateNewCall.xaml
    /// </summary>
    public partial class CreateNewCall : Window
    {
        static ICategoryDal dalCat = Cash.GetCategoryByConfig();
        CategoryBL categorybl = new CategoryBL(dalCat, BlMapper.Instance);
        List<CategoryDTO> categories = new List<CategoryDTO>();
        CategoryDTO category = new CategoryDTO();

        static IcallDal dalCall = Cash.GetCallByConfig();
        CallBL callBl = new CallBL(dalCall, BlMapper.Instance);
        public CreateNewCall()
        {
            InitializeComponent();
            categories = categorybl.GetAllCategories();
            //cbCalls.ItemsSource = categories.Select(c => c.readingType).ToList();
            cbCalls.ItemsSource = categories;
            cbCalls.DisplayMemberPath = "readingType";

        }
        //private void CbCalls_SelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    var selectedItem = cbCalls.SelectedItem as string;
        //    category.readingType = Enum.Parse<YZ_Entities.ReadingType>(selectedItem);//אפשר להמיר לENUM?????????????
        //    int selectedCategoryIndex = cbCalls.SelectedIndex + 1;//לקבלת אינדקס של קטגוריה
        //    category.IdCategory = selectedCategoryIndex;
        //}
        private void CbCalls_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbCalls.SelectedItem == null)
                return;

            category = (CategoryDTO)cbCalls.SelectedItem;
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            CallDTO callDto = new CallDTO()
            {
                Description = txtDescription.Text,
                AdressCall = txtAdress.Text,
                TargeTime = Convert.ToDateTime(dpOpeningTime.Text),
                DateCreated = Convert.ToDateTime(dpTimeTarget.Text),
                Category = category,
            };
            callBl.AddCall(BlMapper.Instance.Map<Call>(callDto));
            MessageBox.Show("Call created successfully!");
        }
    }
}
