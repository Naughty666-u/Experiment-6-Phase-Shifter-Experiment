using P2000;
using P2000.Source;
using SeeSharpTools.JY.DSP.Fundamental;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Experiment6
{
    public partial class MainForm : Form
    {
        private const double SAMPLE_RATE = 50000;
        private const int SAMPLES_TO_ACQUIRE = 5000;
        private const int SAMPLES_TO_RENDER = 500;
        private const double AMP_AO = 2;
        private P2000AITask _aiTask;
        //private P2000AOTask _aoTask;
        private P2000DDSTask _ddsTask;
        private bool _isDAQStarting;
        private double[,] _data;

        private int _ddsChnId;

        public MainForm()
        {
            InitializeComponent();
        }
        /// <summary>
        ///  初始化
        /// </summary>
        /// <param name="expIndex">实验索引号</param>
        private void Init(int expIndex = 0)
        {
            _aiTask = null;
            knobControl.Value = 0;
            startButton.Enabled = true;
            saveButton.Enabled = true;
            _isDAQStarting = false;
            easyChartX.Clear();

            aiTimer.Enabled = false;

        }
        /// <summary>
        /// 保存实验数据
        /// </summary>
        private void Save()
        {
            // --保存easyChartX的图像--
            SaveAsImage(easyChartX, $"{pathTextBox.Text}\\chart.png");
        }
        #region DAQ - AI
        /// <summary>
        ///  数据采集AI任务创建
        /// </summary>
        private void DAQAiCreate()
        {
            int aiChnCount = aiChnCheckedListBox.CheckedIndices.Count;
            if (aiChnCount == 0)
            {
                MessageBox.Show("请选择AI通道！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            _data = new double[SAMPLES_TO_ACQUIRE,aiChnCount];
            aiTimer.Enabled = true;
            aiTimer.Start();

            // init easyChartX
            easyChartX.Clear();
            easyChartX.Series.AdaptSeriesCount(aiChnCount);
            for (int i = 0; i < aiChnCount; i++)
            {
                easyChartX.Series[i].Name = $"AI{aiChnCheckedListBox.CheckedIndices[i]}";
            }

            int[] aiChnIds = aiChnCheckedListBox.CheckedIndices.Cast<int>().ToArray();
            _aiTask = new P2000AITask();
            _aiTask.AddChannel(aiChnIds);
            _aiTask.Mode = AIMode.Continuous;
            _aiTask.SampleRate = SAMPLE_RATE;
            _aiTask.SamplesToAcquire = SAMPLES_TO_ACQUIRE;
            _aiTask.Start();
        }
        /// <summary>
        ///  数据采集AI任务读取数据
        /// </summary>
        private void DAQAiRead()
        {
            if (_aiTask == null) return;
            _aiTask.ReadData(ref _data, SAMPLES_TO_ACQUIRE);

            // 只对第一个通道做零交叉检测
            int zeroCrossIndex = 0;
            for (int i = 1; i < SAMPLES_TO_ACQUIRE; i++)
            {
                if (_data[i - 1, 0] < 0 && _data[i, 0] >= 0)
                {
                    zeroCrossIndex = i;
                    break;
                }
            }

            // 从零交叉点开始取 SAMPLES_TO_RENDER 个点
            double[,] dataRender = new double[SAMPLES_TO_RENDER, _data.GetLength(1)];
            for (int i = 0; i < SAMPLES_TO_RENDER; i++)
            {
                int srcIndex = zeroCrossIndex + i;
                if (srcIndex >= SAMPLES_TO_ACQUIRE)
                    break; // 防止越界
                for (int j = 0; j < _data.GetLength(1); j++)
                {
                    dataRender[i, j] = _data[srcIndex, j];
                }
            }

            double dt_ms = (1.0 / SAMPLE_RATE) * 1000;
            easyChartX.Plot(dataRender, xStart: 0, xIncrement: dt_ms, majorOrder: SeeSharpTools.JY.GUI.MajorOrder.Column);
        }
        /// <summary>
        /// 数据采集AI任务停止
        /// </summary>
        private void DAQAiStop()
        {
            aiTimer.Stop();
            aiTimer.Enabled = false;
            Thread.Sleep(500);
            _aiTask?.Stop();
            _aiTask = null;
        }
        #endregion
        #region DAQ - AO
        private void DAQAoCreate()
        {
            int ddsChnCount =_ddsChnId >= 0 ? 1 : 0;
            if (ddsChnCount == 0)
            {
                MessageBox.Show("请选择AO通道！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            double frequency = knobControl.Value;

            #region AO
            //_aoTask = new P2000AOTask();
            //_aoTask.Mode = AOMode.ContinuousWrapping;

            //int maxUpdateRate = 100000;

            //if (frequency != 0)
            //{
            //    int maxRatio= maxUpdateRate / (int)frequency;
            //    int minRatio = 20;
            //    _aoTask.UpdateRate = (int)frequency * (Math.Max(minRatio,maxRatio));
            //}
            //else
            //{
            //    _aoTask.UpdateRate = (int)UPDATE_RATE;
            //}
            //_aoTask.AddChannel(_ddsChnId);

            //DAQAoWrite(frequency, amp: frequency == 0 ? 0 : AMP_AO);
            //_aoTask.Start();
            #endregion

            #region DDS
            _ddsTask = new P2000DDSTask();
            _ddsTask.AddChannel(_ddsChnId);
            _ddsTask.Start();
            DAQAoWrite(frequency, amp: frequency == 0 ? 0 : AMP_AO);
            #endregion
        }
        private void DAQAoWrite(double frequency,double amp= AMP_AO, AOWaveType waveType= AOWaveType.Sine_Wave)
        {
            #region AO
            //_aoTask?.WriteData(new AOPulse 
            //{
            //    Frequency = frequency,
            //    Amplitude = amp,
            //    Wave = waveType
            //});
            #endregion
            #region DDS
            _ddsTask.WriteData(new DDSData[] {
                new DDSData(waveType,amp,frequency,0,0)
            });
            #endregion
        }
        /// <summary>
        /// 数据采集AO任务停止
        /// </summary>
        private void DAQAoStop()
        {
            #region AO
            //_aoTask?.Stop();
            //_aoTask = null;
            #endregion
            #region DDS
            _ddsTask?.Stop();
            _ddsTask = null;
            #endregion
        }
        #endregion
        /// <summary>
        ///  保存控件为图片
        /// </summary>
        /// <param name="control">控件</param>
        /// <param name="filePath">文件路径</param>
        private void SaveAsImage(Control control, string filePath)
        {
            using (Bitmap bitmap = new Bitmap(control.Width, control.Height))
            {
                control.DrawToBitmap(bitmap, new Rectangle(0, 0, control.Width, control.Height));
                bitmap.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);
            }
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            // 检查路径是否为空
            if (string.IsNullOrEmpty(pathTextBox.Text))
            {
                MessageBox.Show("请选择保存路径！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            // 检查路径是否存在
            if (!System.IO.Directory.Exists(pathTextBox.Text))
            {
                MessageBox.Show("保存路径不存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                Save();
                // 弹消息框提示已经正常存储
                MessageBox.Show("保存成功！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        /// <summary>
        /// AI任务读取计时器Tick事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void aiTimer_Tick(object sender, EventArgs e)
        {
            DAQAiRead();
        }
        #region Event Handlers
        private void expComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isDAQStarting)
            {
                // 提示用户先停止数据采集
                MessageBox.Show("请先停止数据采集！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Init(expComboBox.SelectedIndex);
        }
        private void knobControl_ValueChanged(object Sender)
        {
            knobControlValueLabel.Text = knobControl.Value.ToString("F0");
            #region DDS
            if (_isDAQStarting)
            {
                double frequency = knobControl.Value;
                DAQAoWrite(frequency, amp: frequency == 0 ? 0 : AMP_AO);
            }
            #endregion
        }
        private void selectedDDSComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            _ddsChnId = selectedDDSComboBox.SelectedIndex;
        }
        private void openFolderDlgButton_Click(object sender, EventArgs e)
        {
            var result = folderBrowserDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                var folderPath = folderBrowserDialog.SelectedPath;
                pathTextBox.Text = folderPath;
            }
        }
        private void startButton_Click(object sender, EventArgs e)
        {
            try
            {
                if (aiChnCheckedListBox.CheckedIndices.Count == 0)
                {
                    MessageBox.Show("请选择AI通道！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _isDAQStarting = false;
                    aiChnCheckedListBox.Focus();
                    return;
                }
                if(selectedDDSComboBox.SelectedIndex ==-1)
                {
                    MessageBox.Show("请选择DDS通道！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _isDAQStarting = false;
                    selectedDDSComboBox.Focus();
                    return;
                }
                _isDAQStarting = !_isDAQStarting;
                startButton.Text = !_isDAQStarting ? "开始" : "暂停";
                if (_isDAQStarting)
                {
                    //knobControl.Enabled = false;
                    DAQAiCreate();
                    DAQAoCreate();
                }
                else
                {
                    //knobControl.Enabled = true;
                    DAQAiStop();
                    DAQAoStop();
                }
                expComboBox.Enabled = !_isDAQStarting;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        
        private void quitButton_Click(object sender, EventArgs e)
        {
            // 弹出确认对话框
            var result = MessageBox.Show("是否退出？", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
            if (result != DialogResult.OK) return;
            try
            {
                DAQAiStop();
                DAQAoStop();
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        #endregion


    }
}
