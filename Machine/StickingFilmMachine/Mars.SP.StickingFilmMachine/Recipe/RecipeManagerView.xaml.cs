using Mars.SP.Machine;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.MControl.WPFUserControlLibrary;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace Mars.SP.StickingFilmMachine
{
    /// <summary>
    /// RecipeManagerView.xaml 的交互逻辑
    /// </summary>
    public partial class RecipeManagerView
    {
        public RecipeManagerView()
        {
            InitializeComponent();
            this.DataContext = this;
            this.Loaded += RecipeManagerView_Loaded;
        }

        private void RecipeManagerView_Loaded(object sender, RoutedEventArgs e)
        {
            RecipeManager.Instance.GetRecipes();
            RefershRecipeList();
            RecipeManager.Instance.SetCurrentRecipe(StickFilmMachineStationManager.Instance.CurrentRecipeName);
            this.CurrentRecipe = RecipeManager.Instance.CurrentRecipe;
        }

        public ObservableCollection<Recipe> Recipes { get; set; } = new ObservableCollection<Recipe>();

        private Recipe _currentRecipe;
        public Recipe CurrentRecipe
        {
            get { return _currentRecipe; }
            set 
            { 
                UpdateProperty(ref _currentRecipe, value);
                RecipeManager.Instance.CurrentRecipe = value;
            }
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                InputWindow inputWindow = new InputWindow();
                inputWindow.Title = "输入配方名称";
                ParamDataItemString paramDataItemString = new ParamDataItemString() { Label = "配方名称" };
                inputWindow.ParamDataItem = paramDataItemString;
                if ((bool)inputWindow.ShowDialog())
                {
                    RecipeManager.Instance.Add(paramDataItemString.Value);
                    RefershRecipeList();
                    this.CurrentRecipe = this.Recipes.FirstOrDefault(r => r.Name == paramDataItemString.Value);
                }
            }, isShowMessage: true);
        }

        private void RefershRecipeList()
        {
            this.Recipes.Clear();
            RecipeManager.Instance.Recipes.ForEach(recipe => { this.Recipes.Add(recipe); });
        }

        private void DelBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                RecipeManager.Instance.Del();
                RefershRecipeList();
                if (this.Recipes.Count > 0) this.CurrentRecipe = this.Recipes[0];
            }, isShowMessage: true);
        }

        private void CopyBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                InputWindow inputWindow = new InputWindow();
                inputWindow.Title = "输入配方名称";
                ParamDataItemString paramDataItemString = new ParamDataItemString() { Label = "配方名称" };
                inputWindow.ParamDataItem = paramDataItemString;
                if ((bool)inputWindow.ShowDialog())
                {
                    RecipeManager.Instance.Copy(paramDataItemString.Value);
                    RefershRecipeList();
                    this.CurrentRecipe = this.Recipes.FirstOrDefault(r => r.Name == paramDataItemString.Value);
                }
            }, isShowMessage: true);
        }

        private void ReNameBtn_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                InputWindow inputWindow = new InputWindow();
                inputWindow.Title = "输入配方名称";
                ParamDataItemString paramDataItemString = new ParamDataItemString() { Label = "新配方名称" };
                inputWindow.ParamDataItem = paramDataItemString;
                if ((bool)inputWindow.ShowDialog())
                {
                    RecipeManager.Instance.ReName(paramDataItemString.Value);
                    RefershRecipeList();
                    this.CurrentRecipe = this.Recipes.FirstOrDefault(r => r.Name == paramDataItemString.Value);
                }
            }, isShowMessage: true);
        }

        private void LoadCurrentRecipe_Click(object sender, RoutedEventArgs e)
        {
            ErrorProcessHelper.CatchAndShowMessage(() =>
            {
                if (StationManager.Instance.IsAnyStationState(Core.StateType.Running))
                {
                    MessageBoxHelper.ShowMessage("设备运行中，请停止后再加载！");
                    return;
                }

                RecipeManager.Instance.Save();
                RecipeManager.Instance.LoadCurrentRecipe();
            }, isShowMessage: true);
        }
    }
}
