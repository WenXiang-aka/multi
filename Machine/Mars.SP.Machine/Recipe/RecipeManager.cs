/************************************************************************
 * 项目名称 :  Mars.SP.StickingHeatDissipationPatchMachine
 * 项目描述 :     
 * 类 名 称 :  RecipeManager
 * 版 本 号 :  v1.0.0.0 
 * 说    明 :     
 * 作    者 :  Huangrenjie
 * 创建时间 :  2025/10/11 14:18:10
 * 更新时间 :  2025/10/11 14:18:10
************************************************************************
 * Copyright @ LY 2021. All rights reserved.
************************************************************************/
using Mars.SP.Common;
using Mars.SP.Machine;
using Mars.SP.MControl;
using Mars.SP.MControl.WPFControlLibrary;
using Mars.SP.Vision.Core;
using Mars.SP.Vision.Core.Calib;
using MaterialDesignThemes.Wpf.Converters;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace Mars.SP.Machine
{
    public class RecipeManager : NotifyPropertyChanged
    {
        private RecipeManager() { }

        private static readonly Lazy<RecipeManager> lazy = new Lazy<RecipeManager>(() => new RecipeManager());
        public static RecipeManager Instance { get { return lazy.Value; }}

        [XmlIgnore]
        public List<Recipe> Recipes = new List<Recipe>();

        private Recipe _currentRecipe = new Recipe();
        public Recipe CurrentRecipe
        {
            get { return _currentRecipe; }
            set { UpdateProperty(ref _currentRecipe, value); }
        }

        private string _currentRecipeName;
        public string CurrentRecipeName
        {
            get { return this._currentRecipeName; }
            set { UpdateProperty(ref this._currentRecipeName, value); }
        }

        public string RecipesFilePath
        {
            get
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Recipes\\");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                return path;
            }
        }

        public event Action LoadCurrentRecipeEvent;

        public void GetRecipes()
        {
            this.Recipes.Clear();
            DirectoryInfo directoryInfo = new DirectoryInfo(RecipesFilePath);
            var recipePaths = directoryInfo.GetDirectories();
            if (recipePaths == null || recipePaths.Length == 0) return;
            foreach (var recipe in recipePaths)
            {
                this.Recipes.Add(new Recipe() { Name = recipe.Name, Path = recipe.FullName });
            }
        }

        public void SetCurrentRecipe(string name)
        {
            this.CurrentRecipe = this.GetRecipeByName(name);
        }

        public void SaveCurrentRecipe()
        {
            if (SetCurrentModuleAndSatationName())
            {
                ModuleManager.Instance.Save();
                StationManager.Instance.Save();
            }
        }

        public void LoadCurrentRecipe()
        {
            if (SetCurrentModuleAndSatationName())
            {
                StationManager.Instance.Load();
                LoadCurrentRecipeEvent?.Invoke();
                this.CurrentRecipeName = this.CurrentRecipe.Name;
            }
        }

        public bool SetCurrentModuleAndSatationName()
        {
            if (Directory.Exists(this.CurrentRecipe.Path))
            {
                string modulePath = Path.Combine(this.CurrentRecipe.Path, "Module\\");
                string stationPath = Path.Combine(this.CurrentRecipe.Path, "Station\\");
                ModuleManager.Instance.ModuleFilePath = modulePath;
                StationManager.Instance.StationFilePath = stationPath;

                CalibManager.Instance.CalibRotationCenterPath = RecipeManager.Instance.CurrentRecipe.Path + CalibManager.Instance.CalibRotationCenterPartPath;
            }
            else
            {
                MessageBoxHelper.ShowMessage("配方不存在!");
                return false;
            }

            return true;
        }

        public void Add(string name)
        {
            DirectoryInfo directoryInfo = new DirectoryInfo(RecipesFilePath + name);
            if (directoryInfo.Exists)
            {
                MessageBoxHelper.ShowMessage("已有同名配方！请重命名");
            }

            //hrj 1011做真正创建操作
            {
                string modulePath = Path.Combine(directoryInfo.FullName, "Module\\");
                string stationPath = Path.Combine(directoryInfo.FullName, "Station\\");
                string calibRoationpPath = directoryInfo.FullName + CalibManager.Instance.CalibRotationCenterPartPath;
                IOHelper.CopyDirectory(ModuleManager.Instance.ConfigModuleFilePath, modulePath);
                IOHelper.CopyDirectory(StationManager.Instance.ConfigStationFilePath, stationPath);
                IOHelper.CopyDirectory(CalibManager.Instance.CalibRotationCenterConfigPath, calibRoationpPath);
                this.GetRecipes();
                //this.CurrentRecipe = this.GetRecipeByName(name);
            }
        }

        public void Del()
        {
            if (StationManager.Instance.IsAnyStationState(Core.StateType.Running))
            {
                MessageBoxHelper.ShowMessage("设备运行中，请停止后再加载！");
                return;
            }

            if (MessageBoxHelper.ShowYesNo($"是否删除该配方:{this.CurrentRecipe.Name}"))
            {
                DirectoryInfo directoryInfo = new DirectoryInfo(this.CurrentRecipe.Path);
                if (directoryInfo.Exists) { directoryInfo.Delete(true); };
                this.Recipes.Remove(this.CurrentRecipe);
                //if (this.Recipes.Count > 0) this.CurrentRecipe = this.Recipes[0];
            }
        }

        public void Copy(string name)
        {
            DirectoryInfo directoryInfo = new DirectoryInfo(RecipesFilePath + name);
            if (CheckCopyRecipe(name, directoryInfo))
            {
                IOHelper.CopyDirectory(this.CurrentRecipe.Path, directoryInfo.FullName);
                this.GetRecipes();
                //this.CurrentRecipe = this.GetRecipeByName(name);
            }
        }

        private bool CheckCopyRecipe(string name, DirectoryInfo directoryInfo)
        {
            bool rtn = true;
            if (this.CurrentRecipe == null)
            {
                MessageBoxHelper.ShowMessage("请选中一个配方！");
                rtn = false;
                return rtn;
            }

            if (directoryInfo.Exists)
            {
                MessageBoxHelper.ShowMessage("已有同名配方！请重命名");
                rtn = false;
                return rtn;
            }

            if (!Directory.Exists(this.CurrentRecipe.Path))
            {
                MessageBoxHelper.ShowMessage("配方不存在");
                rtn = false;
                return rtn;
            }

            return rtn;
        }

        public void ReName(string name)
        {
            DirectoryInfo directoryInfo = new DirectoryInfo(RecipesFilePath + name);

            if (directoryInfo.Exists)
            {
                MessageBoxHelper.ShowMessage("已有同名配方！请重命名");
                return;
            }

            DirectoryInfo directoryInfoCurrent = new DirectoryInfo(this.CurrentRecipe.Path);
            directoryInfoCurrent.MoveTo(directoryInfo.FullName);
            this.GetRecipes();
            //this.CurrentRecipe = this.GetRecipeByName(name);
        }

        public Recipe GetRecipeByName(string name)
        {
            return this.Recipes.FirstOrDefault(r => r.Name == name);
        }

        private string _recipeFileName => RecipesFilePath + "recipe";
        public void Save()
        {
            DirectoryInfo directoryInfo = new DirectoryInfo(this.CurrentRecipe.Path);

            if (!directoryInfo.Exists)
            {
                MessageBoxHelper.ShowMessage($"{this.CurrentRecipe.Path}路径不存在！");
                return;
            }

            SerializeHelper.Save(this, _recipeFileName);
        }

        public void Load()
        {
            var recipeManager = SerializeHelper.Load<RecipeManager>(this.GetType(), _recipeFileName);
            this.GetRecipes();
            this.CurrentRecipe = this.GetRecipeByName(recipeManager.CurrentRecipe.Name);
            this.CurrentRecipeName = this.CurrentRecipe.Name;
        }
    }
}