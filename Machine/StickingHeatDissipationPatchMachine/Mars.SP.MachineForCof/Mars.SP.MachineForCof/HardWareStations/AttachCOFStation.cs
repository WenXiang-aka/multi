using HalconDotNet;
using Mars.SP.Common;
using Mars.SP.HardWare;
using Mars.SP.Machine;
using Mars.SP.MControl;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Media.Animation;
using System.Xml.Serialization;

namespace Mars.SP.MachineForCof
{
    public class AttachCOFStation : HardwareStationBase
    {
        public event Action ShowCamWindowEvent;
        public void ShowCamWindow() => ShowCamWindowEvent?.Invoke();
        [XmlIgnore]
        public HWindow hWindowUpFilm;
        [XmlIgnore]
        public HWindow hWindowDownFilm;
        [XmlIgnore]
        public HWindow hWindowProduct ;
        private IModule _module;
        [XmlIgnore]
        public IModule Module
        {
            get { return _module; }
            set { UpdateProperty(ref _module, value); }
        }

        private DemoUIBase _demoUIBase = null;
        [XmlIgnore]
        public override DemoUIBase DemoUIBase
        {
            get
            {
                if (_demoUIBase == null)
                    _demoUIBase = new AttachCOFStationDemoView(this);

                this.ShowCamWindow();
                return _demoUIBase;
            }
            set => _demoUIBase = value;
        }

        public AttachCOFStation()
        {
            this.DisplayName = "贴膜站";
        }

        [Browsable(true)]
        public string SuckerFilmModuleName { get; set; }
        [XmlIgnore]
        public SuckFilmSingleCamSingleSuckerModuleWithAAxis SuckerFilmModule { get; set; }
        [Browsable(true)]
        public string UpAttachFilmModuleName { get; set; }
        [XmlIgnore]
        public AttachFilmSingleCamSingleSuckerModuleWithAAxis UpAttachFilmModule { get; set; }

        [Browsable(true)]
        public string DownAttachFilmModuleName { get; set; }
        [XmlIgnore]
        public AttachFilmSingleCamSingleSuckerModuleWithAAxisDown DownAttachFilmModule { get; set; }

        [Browsable(true)]
        public string FeederModuleName { get; set; }
        [XmlIgnore]
        public FeederWithoutAxisPos FeederModule { get; set; }
        [Browsable(true)]
        public string UpSupportModuleName { get; set; }
        [XmlIgnore]
        public AttachFilmSupportModule UpSupportModule { get; set; }
        [Browsable(true)]
        public string DownSupportModuleName { get; set; }
        [XmlIgnore]
        public AttachFilmSupportModule DownSupportModule { get; set; }

        public ParamDataItemBool EnableUpAttach { get; set; } = new ParamDataItemBool() { Label = "开启上贴膜", Value = true };
        public ParamDataItemBool EnableDownAttach { get; set; } = new ParamDataItemBool() { Label = "开启下贴膜", Value = true };
        public ParamDataItemInt AttachFpcIndex { get; set; } = new ParamDataItemInt { Label = "贴膜索引", Value = 5 };
        private Tape Tape => StickFilmMachineStationManager.Instance.Tape;
        public bool EnbleAttach => this.EnableUpAttach.Value || this.EnableDownAttach.Value;
        public override bool Initialize()
        {
            foreach (var item in Modules)
            {
                item.Initialize();
            }

            if (this.AttchLogType == LogType.Attach1)
            {
                StickFilmMachineStationManager.Instance.GetAttach1XOffset -= Instance_GetAttach1XOffset;
                StickFilmMachineStationManager.Instance.GetAttach1XOffset += Instance_GetAttach1XOffset;
                StickFilmMachineStationManager.Instance.PreTapePositioningEvent -= Instance_PreTapePositioningEvent;
                StickFilmMachineStationManager.Instance.PreTapePositioningEvent += Instance_PreTapePositioningEvent;
            }

            this.HardWaresAndParams.Params.Add(EnableUpAttach);
            this.HardWaresAndParams.Params.Add(EnableDownAttach);
            this.HardWaresAndParams.Params.Add(AttachFpcIndex);

            return base.Initialize();
        }

        private bool Instance_PreTapePositioningEvent()
        {
            bool rtn = true;
            rtn &= this.UpSupportModule.RetractSupport();
            if (rtn) rtn &= this.DownSupportModule.PreTapePositioningEvent();
            return rtn;
        }

        public double Instance_GetAttach1XOffset(HWindow hWindow)
        {
            double rtn = double.NaN;
            try
            {
                if (!this.UpAttachFilmModule.IsUseCam.Value) return 0;

                if (this.IsAutoRun.Value)
                {
                    var fpc = this.Tape.GetFPCByIndex(this.AttachFpcIndex.Value);
                    if (fpc == null) return rtn;
                }
              
                if (hWindow != null) this.UpAttachFilmModule.SetHWindow(hWindow, hWindow, hWindow);
                //if (!this.UpAttachFilmModule.IsProductCamAlgorExcuteSucceed)
                this.UpAttachFilmModule.CameraTPProduct();
                if (this.UpAttachFilmModule.IsProductCamAlgorExcuteSucceed)
                {
                    rtn = this.UpAttachFilmModule.ProdutPosBaseX.Value - this.UpAttachFilmModule.ProductPointxyr.X;
                }
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                //this.UpAttachFilmModule.IsProductCamAlgorExcuteSucceed = false;
            }

            return rtn;
        }

        public override bool IniHardware()
        {
            this.SuckerFilmModule = Modules.FirstOrDefault(m => m.Name == this.SuckerFilmModuleName) as SuckFilmSingleCamSingleSuckerModuleWithAAxis;
            this.UpAttachFilmModule = Modules.FirstOrDefault(m => m.Name == this.UpAttachFilmModuleName) as AttachFilmSingleCamSingleSuckerModuleWithAAxis;
            this.DownAttachFilmModule = Modules.FirstOrDefault(m => m.Name == this.DownAttachFilmModuleName) as AttachFilmSingleCamSingleSuckerModuleWithAAxisDown;
            this.FeederModule = Modules.FirstOrDefault(m => m.Name == this.FeederModuleName) as FeederWithoutAxisPos;
            this.UpSupportModule = Modules.FirstOrDefault(m => m.Name == this.UpSupportModuleName) as AttachFilmSupportModule;
            this.DownSupportModule = Modules.FirstOrDefault(m => m.Name == this.DownSupportModuleName) as AttachFilmSupportModule;

            return base.IniHardware();
        }

        public override bool PreDoAction()
        {
            return base.PreDoAction();
        }


        private Task<bool> taskSuckFilm = null;

        public override bool GetIsImmediatelyBusy()
        {
            if (this.IsBusy) return true;

            FPC fpc = this.Tape.GetFPCByIndex(this.AttachFpcIndex.Value);

            if (fpc != null && fpc.IsPreCheckOK && this.EnableUpAttach.Value && !fpc.IsAttachedUp)
            {
                this.IsBusy = true;
                return true;
            }

            if (fpc != null && fpc.IsPreCheckOK && this.EnableDownAttach.Value && !fpc.IsAttachedDown)
            {
                this.IsBusy = true;
                return true;
            }

            return false;
        }

        public override bool Action(bool isContinual = false)
        {
            bool rtn = true;
            this.IsBusy = false;
            FPC fpc = null;
            if (this.IsAutoRun.Value)
            {
                while (true)
                {
                    if (this.StateType == Core.StateType.Stoped) return false;

                    fpc = this.Tape.GetFPCByIndex(this.AttachFpcIndex.Value);
                    if (fpc != null && fpc.IsPreCheckOK && this.EnableUpAttach.Value && !fpc.IsAttachedUp) break;
                    if (fpc != null && fpc.IsPreCheckOK && this.EnableDownAttach.Value && !fpc.IsAttachedDown) break;
                    if (fpc != null)
                    {
                        this.UpAttachFilmModule.CurrentFPC = fpc;
                        this.DownAttachFilmModule.CurrentFPC = fpc;
                    }

                    Thread.Sleep(200);
                }
            }

            this.IsBusy = true;

            bool isSuckerHaveFilm = false;
            Task<bool> upRecheckTask = null;

            if (this.EnbleAttach)
            {

                rtn = this.SuckerFilmModule.SuckerIsHaveFilm(out isSuckerHaveFilm);
                if (!rtn)
                {
                    this.ShowErrMessageBox("获取吸嘴真空状态异常！请检查吸嘴是否有异物物或真空阈值设置异常！");
                    return rtn;
                }

                bool isUpAttach = rtn && this.EnableUpAttach.Value;
                if (this.IsAutoRun.Value) isUpAttach = isUpAttach && fpc != null && !fpc.IsAttachedUp;

                if (isUpAttach)
                {
                    if (!isSuckerHaveFilm && this.IsTaskNeedRerun(taskSuckFilm))
                    {
                        taskSuckFilm = GetFeedAndTpFilmTask();
                        taskSuckFilm.Start();
                    }

                    Task<bool> taskTPProduct = Task.Run(() =>
                    {
                        return TPUpProduct();
                    });

                    this.WaitTaskSuckFilm(ref rtn, ref isSuckerHaveFilm);

                    if (rtn || isSuckerHaveFilm)
                    {
                        Task<bool> tpFilmTask = null;
                        if (isSuckerHaveFilm)
                        {
                            tpFilmTask = Task<bool>.Run(() =>
                            {
                                bool rtn1 = true;
                                if (rtn1) rtn1 &= this.UpAttachFilmModule.CameraTPFilm();

                                if (this.UpAttachFilmModule.IsUpFilmCamAlgorExcuteSucceed)
                                {
                                    taskSuckFilm = GetFeedAndTpFilmTask(false);
                                    taskSuckFilm.Start();
                                }

                                return rtn1;
                            });
                        }
                        else
                        {
                            tpFilmTask = Task<bool>.Run(() =>
                            {
                                bool rtn1 = true;
                                if (rtn1) rtn1 &= this.SuckerFilmModule.SuckFilm();
                                if (rtn1) rtn1 &= this.UpAttachFilmModule.CameraTPFilm();

                                if (this.UpAttachFilmModule.IsUpFilmCamAlgorExcuteSucceed)
                                {
                                    taskSuckFilm = GetFeedAndTpFilmTask(false);
                                    taskSuckFilm.Start();
                                }
                                return rtn1;
                            });
                        }


                        Task.WaitAll(tpFilmTask, taskTPProduct);


                        bool task1Result = (tpFilmTask.Status == TaskStatus.RanToCompletion) && tpFilmTask.Result;
                        bool taskTPProductResult = (taskTPProduct.Status == TaskStatus.RanToCompletion) && taskTPProduct.Result;
                        rtn &= task1Result && taskTPProductResult;

                        if (!task1Result || !this.UpAttachFilmModule.IsUpFilmCamAlgorExcuteSucceed)
                        {
                            string msg = "上贴膜，吸膜/拍膜失败！否再次拍膜，点击“否”程序将停止！";
                            if (this.ShowYesNoMessageBox(msg))
                            {
                                if (this.ShowYesNoMessageBox(msg, () =>
                                {
                                    bool rtn1 = true;
                                    rtn1 = this.SuckerFilmModule.SuckerIsHaveFilm(out isSuckerHaveFilm);
                                    if (rtn1 && !isSuckerHaveFilm) if (rtn1) rtn1 &= this.SuckerFilmModule.SuckFilm();
                                    if (rtn1) rtn1 &= this.UpAttachFilmModule.CameraTPFilm();
                                    return rtn1;
                                }))
                                {
                                    rtn = true;
                                }
                                else
                                {
                                    return false;
                                }
                            }
                            else
                            {
                                return false;
                            }
                        }

                        if (!taskTPProductResult || !this.UpAttachFilmModule.IsProductCamAlgorExcuteSucceed)
                        {
                            
                            if (this.ShowYesNoMessageBox("上贴膜，获取产品位置失败！是否跳过？点击“否”将重新进行拍膜流程！"))
                            {
                                if (fpc != null) fpc.IsPreCheckOK = false;
                                return true;
                            }
                            else
                            {
                                if (this.ShowYesNoMessageBox("上贴膜，拍膜失败？继续拍膜操作，点击“否”程序将停止！", () => this.TPUpProduct()))
                                {
                                    rtn = true;
                                }
                                else
                                {
                                    if (taskSuckFilm != null) this.cts.Cancel();
                                    return false;
                                }
                            }
                        }

                        if (rtn) rtn &= this.UpAttachFilmModule.AttachFilm();
                        if (rtn) rtn &= this.UpAttachFilmModule.MoveToProdutTPYMinPos();
                        if (rtn) rtn &= this.UpAttachFilmModule.CamCheckAttach(false);

                        if (rtn && fpc != null)
                        {
                            fpc.IsAttachedUp = true;
                            fpc.IsRecheckOKUp = this.UpAttachFilmModule.IsAttachOffsetOK.Value;
                        }
                    }
                }

                bool isDownAttach = rtn && this.EnableDownAttach.Value;
                if (this.IsAutoRun.Value) isDownAttach = isDownAttach && fpc != null && !fpc.IsAttachedDown;

                if (isDownAttach)
                {
                    rtn = this.SuckerFilmModule.SuckerIsHaveFilm(out isSuckerHaveFilm);
                    if (!isSuckerHaveFilm && this.IsTaskNeedRerun(taskSuckFilm))
                    {
                        taskSuckFilm = GetFeedAndTpFilmTask();
                        taskSuckFilm.Start();
                    }

                    Task<bool> tpProducttask = Task.Run(() =>
                    {
                        return TPDownProduct();
                    });

                    this.WaitTaskSuckFilm(ref rtn, ref isSuckerHaveFilm);

                    if (rtn || isSuckerHaveFilm)
                    {
                        Task<bool> tpFilmTask = null;
                        if (isSuckerHaveFilm)
                        {
                            tpFilmTask = Task.Run(() =>
                            {
                                bool rtn1 = true;
                                if (rtn1) rtn1 &= this.DownAttachFilmModule.CameraTPFilm();
                                if (this.DownAttachFilmModule.IsUpFilmCamAlgorExcuteSucceed)
                                {
                                    taskSuckFilm = GetFeedAndTpFilmTask(false);
                                    taskSuckFilm.Start();
                                }
                                return rtn1;
                            });
                        }
                        else
                        {
                            tpFilmTask = Task.Run(() =>
                            {
                                bool rtn1 = true;
                                if (rtn1) rtn1 &= this.SuckerFilmModule.SuckFilm();
                                if (rtn1) rtn1 &= this.DownAttachFilmModule.CameraTPFilm();

                                if (this.DownAttachFilmModule.IsUpFilmCamAlgorExcuteSucceed)
                                {
                                    taskSuckFilm = GetFeedAndTpFilmTask(false);
                                    taskSuckFilm.Start();
                                }

                                return rtn1;
                            });
                        }


                        Task.WaitAll(tpFilmTask, tpProducttask);

                        bool task1Result = (tpFilmTask.Status == TaskStatus.RanToCompletion) && tpFilmTask.Result;
                        bool task2Result = (tpProducttask.Status == TaskStatus.RanToCompletion) && tpProducttask.Result;
                        if (!task1Result || !this.DownAttachFilmModule.IsUpFilmCamAlgorExcuteSucceed)
                        {
                            string msg = "下贴膜，吸膜/拍膜失败！是否再次拍膜，点击“否”程序将停止！";
                            if (this.ShowYesNoMessageBox(msg))
                            {
                                if (this.ShowYesNoMessageBox(msg, () =>
                                {
                                    bool rtn1 = true;
                                    rtn1 = this.SuckerFilmModule.SuckerIsHaveFilm(out isSuckerHaveFilm);
                                    if (rtn1 && !isSuckerHaveFilm) if (rtn1) rtn1 &= this.SuckerFilmModule.SuckFilm();
                                    if (rtn1) rtn1 &= this.DownAttachFilmModule.CameraTPFilm();
                                    return rtn1;
                                }))
                                {
                                    rtn = true;
                                }
                                else
                                {
                                    return false;
                                }
                            }
                            else return false;
                        }

                        if (!task2Result || !this.DownAttachFilmModule.IsProductCamAlgorExcuteSucceed)
                        {
                          
                            if (this.ShowYesNoMessageBox("下贴膜，获取产品位置失败！是否跳过？点击“否”将重新进行拍膜流程！"))
                            {
                                if (fpc != null) fpc.IsPreCheckOK = false;
                                return true;
                            }
                            else
                            {
                                if (this.ShowYesNoMessageBox("下贴膜，拍膜失败是否继续拍膜操作，点击“否”程序将停止！", () => this.TPDownProduct()))
                                {
                                    rtn = true;
                                }
                                else
                                {
                                    if (taskSuckFilm != null) this.cts.Cancel();
                                    return false;
                                }
                            }
                        }


                        rtn &= tpFilmTask.Status == TaskStatus.RanToCompletion && tpProducttask.Status == TaskStatus.RanToCompletion;
                        if (rtn) rtn &= this.DownAttachFilmModule.AttachFilm();
                        if (rtn) rtn &= this.DownAttachFilmModule.CamCheckAttach(false);

                        if (rtn) this.IsBusy = false;
                        if (rtn && fpc != null)
                        {
                            fpc.IsAttachedDown = true;
                            fpc.IsRecheckOKDown = this.DownAttachFilmModule.IsAttachOffsetOK.Value;
                        }

                        if (rtn) rtn &= this.DownAttachFilmModule.MoveToUpSafePos();
                    }
                }

                fpc.RecheckDownOffset = this.DownAttachFilmModule.CurrentFPC?.RecheckDownOffset;
                fpc.RecheckUpOffset = this.UpAttachFilmModule.CurrentFPC?.RecheckUpOffset;

                if (rtn) this.SaveAttachFilmData(fpc);

                if (rtn) this.IsBusy = false;

                if (rtn && this.EnableUpAttach.Value && !this.EnableDownAttach.Value)
                {
                    if (rtn) rtn &= this.DownSupportModule.RetractHalfSupport();
                }

                if (rtn && this.EnableDownAttach.Value && !this.EnableUpAttach.Value)
                {
                    if (rtn) rtn &= this.UpSupportModule.RetractHalfSupport();
                }

                Task retractSupport = null;
                if (rtn) retractSupport = Task.Run(() => this.UpSupportModule.RetractSupport());

                // if (this.IsAutoRun.Value)
                {
                    if (rtn)
                    {
                        rtn = this.SuckerFilmModule.SuckerIsHaveFilm(out isSuckerHaveFilm);
                        this.WaitTaskSuckFilm(ref rtn, ref isSuckerHaveFilm);

                        if (rtn) rtn &= this.SuckerFilmModule.SuckFilm();
                        if (rtn) rtn &= this.DownAttachFilmModule.CameraTPFilm();
                    }
                }

                retractSupport?.Wait();
            }

            return rtn;
        }


        public override void DoActionFinally(bool isOK)
        {
            if (!isOK)
            {
                if (taskSuckFilm != null) this.cts.Cancel();
            }
        }

        private bool IsTaskNeedRerun(Task<bool> task)
        {
            return task == null || task.IsFaulted || task.IsCanceled || (task.IsCompleted && !task.Result);
        }


        private bool TPDownProduct()
        {
            bool rtn1 = true;
            if (rtn1) rtn1 &= this.DownSupportModule.RetractSupport();
            if (rtn1) rtn1 &= this.UpSupportModule.StrechSupport();
            if (rtn1) rtn1 &= this.DownAttachFilmModule.CameraTPProduct(false);
            return rtn1;
        }

        private bool TPUpProduct()
        {
            bool rtn1 = true;
            if (rtn1) rtn1 &= this.UpSupportModule.RetractSupport();
            if (rtn1) rtn1 &= this.DownSupportModule.StrechSupport();
            if (rtn1) rtn1 &= this.UpAttachFilmModule.CameraTPProduct(false);
            return rtn1;
        }

        private void WaitTaskSuckFilm(ref bool rtn, ref bool isSuckerHaveFilm)
        {
            if (!isSuckerHaveFilm && taskSuckFilm != null)
            {
                if (taskSuckFilm.IsFaulted)
                    rtn = false;
                else
                {
                    taskSuckFilm.Wait();
                    rtn &= taskSuckFilm.Result;
                }
            }

            if (isSuckerHaveFilm) rtn = true;

            if (!rtn)
            {
                rtn = this.SuckerFilmModule.SuckerIsHaveFilm(out isSuckerHaveFilm);
                if (!isSuckerHaveFilm & rtn)
                    rtn = this.ShowYesNoMessageBox("吸膜失败！，点击“是”，将重新吸膜，点击“否”将退出", () => this.GetFeedAndTpFilm());
            }
        }

        private CancellationTokenSource cts = new CancellationTokenSource();
        private Task<bool> GetFeedAndTpFilmTask(bool isMove = true)
        {
            if (cts == null) cts = new CancellationTokenSource();
            if (cts.IsCancellationRequested)
            {
                cts = new CancellationTokenSource();
            }
            return new Task<bool>(() =>
            {
                return GetFeedAndTpFilm(isMove);
            }, cts.Token);
        }

        private bool GetFeedAndTpFilm(bool isMove = true)
        {
            bool isfeedHaveFilm = false;
            bool rtn1 = true;
            //bool isSuckerIsHaveFilm = false;

            //if (rtn1) rtn1 &= this.SuckerFilmModule.SuckerIsHaveFilm(out isSuckerIsHaveFilm);
            //if (rtn1 && !isSuckerIsHaveFilm)
            {
                if (rtn1) rtn1 &= FeederModule.IsHaveFilm(out isfeedHaveFilm);
                if (rtn1 && !isfeedHaveFilm)
                {
                    if (rtn1) rtn1 &= this.FeederModule.Feed();
                }

                if (this.EnbleAttach && rtn1)
                {
                    if (rtn1)
                    {
                        this.SuckerFilmModule.CameraTPFilmCancelTokenSource = cts;
                        rtn1 &= this.SuckerFilmModule.CameraTPFilm(isMove);
                    }
                }
            }

            return rtn1;
        }

        public bool SuckFilm()
        {
            bool rtn = this.SuckerFilmModule.SuckerIsHaveFilm(out bool isSuckerIsHaveFilm);
            if (!rtn)
            {
                this.ShowErrMessageBox("获取吸嘴真空状态异常！请检查吸嘴是否有异物物或真空阈值设置异常！");
                return rtn;
            }

            if (rtn)
            {
                if (!isSuckerIsHaveFilm)
                {
                    taskSuckFilm = GetFeedAndTpFilmTask();
                    taskSuckFilm.Start();
                }

                taskSuckFilm.Wait();
                rtn &= taskSuckFilm.Result;

                if(rtn) this.SuckerFilmModule.SuckFilm();
            }

            return rtn;
        }

        public void AttachUpFilm()
        {
           
            bool rtn = this.SuckerFilmModule.SuckerIsHaveFilm(out bool isSuckerIsHaveFilm);
            if (!rtn)
            {
                this.ShowErrMessageBox("获取吸嘴真空状态异常！请检查吸嘴是否有异物物或真空阈值设置异常！");
                return;
            }

            if (rtn && this.EnableUpAttach.Value)
            {
                if ((taskSuckFilm == null || taskSuckFilm.IsCompleted) && !isSuckerIsHaveFilm)
                {
                    taskSuckFilm = GetFeedAndTpFilmTask();
                    taskSuckFilm.Start();
                }

                Task taskTPProduct = Task.Run(() =>
                {
                    bool rtn1 = true;
                    if (rtn1) rtn1 &= this.UpSupportModule.RetractSupport();
                    if (rtn1) rtn1 &= this.DownSupportModule.StrechSupport();
                    if (rtn1) rtn1 &= this.UpAttachFilmModule.CameraTPProduct();
                    return rtn1;
                });

                taskSuckFilm.Wait();
                rtn &= taskSuckFilm.Result;


                if (rtn)
                {
                    Task task1 = null;
                    if (isSuckerIsHaveFilm)
                    {
                        task1 = Task.Run(() =>
                        {
                            bool rtn1 = true;
                            if (rtn1) rtn1 &= this.UpAttachFilmModule.CameraTPFilm();
                        });
                    }
                    else
                    {
                        task1 = Task.Run(() =>
                        {
                            bool rtn1 = true;
                            if (rtn1) rtn1 &= this.SuckerFilmModule.SuckFilm();
                            if (rtn1) rtn1 &= this.UpAttachFilmModule.CameraTPFilm();

                        });
                    }

                    Task.WaitAll(task1, taskTPProduct);
                    rtn &= task1.Status == TaskStatus.RanToCompletion && !task1.IsFaulted && taskTPProduct.Status == TaskStatus.RanToCompletion && !taskTPProduct.IsFaulted;
                    if (rtn) rtn &= this.UpAttachFilmModule.AttachFilm();
                    if (rtn) rtn &= this.UpAttachFilmModule.CamCheckAttach();
                }
            }
        }

        public void AttachDownFilm()
        {

            bool isSuckerHaveFilm = false;
            bool rtn = this.SuckerFilmModule.SuckerIsHaveFilm(out isSuckerHaveFilm);
            if ((taskSuckFilm == null || taskSuckFilm.IsCompleted) && !isSuckerHaveFilm)
            {
                taskSuckFilm = GetFeedAndTpFilmTask();
                taskSuckFilm.Start();
            }

            Task task2 = Task.Run(() =>
            {
                bool rtn1 = true;
                if (rtn1) rtn1 &= this.DownSupportModule.RetractSupport();
                if (rtn1) rtn1 &= this.UpSupportModule.StrechSupport();
                if (rtn1) rtn1 &= this.DownAttachFilmModule.CameraTPProduct(false);
                return rtn1;
            });

            taskSuckFilm.Wait();
            rtn &= taskSuckFilm.Result;

            if (rtn)
            {
                Task task1 = null;
                if (isSuckerHaveFilm)
                {
                    task1 = Task.Run(() =>
                    {
                        bool rtn1 = true;
                        if (rtn1) rtn1 &= this.DownAttachFilmModule.CameraTPFilm();
                    });
                }
                else
                {
                    task1 = Task.Run(() =>
                    {
                        bool rtn1 = true;
                        if (rtn1) rtn1 &= this.SuckerFilmModule.SuckFilm();
                        if (rtn1) rtn1 &= this.DownAttachFilmModule.CameraTPFilm();
                    });
                }


                Task.WaitAll(task1, task2);
                rtn &= task1.Status == TaskStatus.RanToCompletion && task2.Status == TaskStatus.RanToCompletion && task1.Exception == null && task2.Exception == null;
                if (rtn) rtn &= this.DownAttachFilmModule.AttachFilm();
                if (rtn) rtn &= this.DownAttachFilmModule.CamCheckAttach();
            }
        }


        public void SetHWindow(HWindow hWindowUpFilm, HWindow hWindowDownFilm, HWindow hWindowProduct)
        {
            this.SuckerFilmModule.SetHWindow(hWindowUpFilm, hWindowDownFilm);
            this.UpAttachFilmModule.SetHWindow(hWindowDownFilm, hWindowProduct, hWindowProduct);
            this.UpAttachFilmModule.SetHWindow(hWindowDownFilm, hWindowProduct, hWindowProduct);
            this.DownAttachFilmModule.SetHWindow(hWindowDownFilm, hWindowProduct, hWindowProduct);
            this.DownAttachFilmModule.SetHWindow(hWindowDownFilm, hWindowProduct, hWindowProduct);
        }

        public LogType AttchLogType = LogType.Attach1;
        public void SaveAttachFilmData(FPC fpc)
        {

            string fileName = LogHelper.Path + $"贴膜及复检具体参数{DateTime.Now.ToString("yy_MM_dd")}.csv";
            List<string> logs = new List<string>();
            //LogOffsetStrHead = new List<string>() { };
            //logs.Add($"上角度:{strlist[2]},上距离:{strlist[3]},下角度:{strlist[4]},下距离:{strlist[5]},左角度:{strlist[6]},左距离:{strlist[7]},右角度:{strlist[8]},右距离:{strlist[9]}");

            if (!File.Exists(fileName))
            {
                logs.Add("序号,预检,上贴膜,下贴膜,上复检,下复检,上复检X,上复检Y,上复检R,下复检X,下复检Y,下复检R,工站");
            }

            if (fpc != null)
            {

                logs.Add($"{fpc.Index},{fpc.IsPreCheckOK}," +
                    $"{fpc.IsAttachedUp},{fpc.IsAttachedDown}," + 
                    $"{fpc.IsRecheckedUp},{fpc.IsRecheckedDown}," +
                    $"{fpc.RecheckUpOffset?.X},{fpc.RecheckUpOffset?.Y},{fpc.RecheckUpOffset?.R}," +
                    $"{fpc.RecheckDownOffset?.X},{fpc.RecheckDownOffset?.Y},{fpc.RecheckDownOffset?.R},{this.DisplayName}");

                LogHelper.WriteFile(logs, fileName);
            }
        }
        public override void AddInfo(string info)
        {
            AddInfo(info, AttchLogType);
        }

        public override string AddWarning(string warning)
        {
            return AddWarning(warning, AttchLogType);
        }

        public override string AddError(string error, LogType logType = LogType.Error)
        {
            return AddError(error, AttchLogType, logType);
        }  
    }

 
}
