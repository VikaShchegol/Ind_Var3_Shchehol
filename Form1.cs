using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Forms;

namespace Indiv_Variant3_WinForms
{
    public partial class Form1 : Form
    {
        private readonly object _sync = new object();

        private readonly List<WorkerInfo> _workers = new List<WorkerInfo>();
        private readonly Queue<WorkerInfo> _launchOrder = new Queue<WorkerInfo>();

        private int _nextId = 1;
        private int _maxResources = 6;
        private int _usedResources = 0;

        private volatile bool _isClosing = false;

        public Form1()
        {
            InitializeComponent();
            ConfigureGrid();
            _maxResources = (int)numMaxResources.Value;
            UpdateHeaderInfo();
            WriteLog("Систему запущено. Готово до створення потоків.");

            this.FormClosing += Form1_FormClosing;
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            _isClosing = true;

            lock (_sync)
            {
                foreach (var worker in _workers)
                {
                    worker.StopRequested = true;
                }

                Monitor.PulseAll(_sync);
            }
        }

        private void ConfigureGrid()
        {
            dgvThreads.Columns.Clear();
            dgvThreads.Columns.Add("Id", "ID");
            dgvThreads.Columns.Add("Type", "Тип");
            dgvThreads.Columns.Add("Need", "Потрібно ресурсів");
            dgvThreads.Columns.Add("State", "Стан");
            dgvThreads.Columns.Add("Action", "Поточна дія");
            dgvThreads.Columns.Add("Progress", "Прогрес");
            dgvThreads.Columns.Add("StartTime", "Час запуску");

            dgvThreads.Columns["Id"].Width = 55;
            dgvThreads.Columns["Type"].Width = 80;
            dgvThreads.Columns["Need"].Width = 140;
            dgvThreads.Columns["State"].Width = 120;
            dgvThreads.Columns["Action"].Width = 280;
            dgvThreads.Columns["Progress"].Width = 90;
            dgvThreads.Columns["StartTime"].Width = 120;
        }

        private void startType1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CreateWorker(1);
        }

        private void startType2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CreateWorker(2);
        }

        private void startType3ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CreateWorker(3);
        }

        private void deleteFirstToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DeleteFirstWorker();
        }

        private void clearLogToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_isClosing) return;

            rtbLog.Clear();
            WriteLog("Журнал очищено.");
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void numMaxResources_ValueChanged(object sender, EventArgs e)
        {
            lock (_sync)
            {
                _maxResources = (int)numMaxResources.Value;
                WriteLog($"Максимальну кількість ресурсів змінено на {_maxResources}.");
                Monitor.PulseAll(_sync);
            }

            RefreshGrid();
            UpdateHeaderInfo();
        }

        private void timerRefresh_Tick(object sender, EventArgs e)
        {
            RefreshGrid();
            UpdateHeaderInfo();
        }

        private void CreateWorker(int type)
        {
            var worker = new WorkerInfo
            {
                Id = _nextId++,
                Type = type,
                NeededResources = type,
                State = WorkerState.New,
                ActionText = "Створено",
                StartTime = DateTime.Now
            };

            worker.Thread = new Thread(() => WorkerProc(worker))
            {
                IsBackground = true
            };

            lock (_sync)
            {
                _workers.Add(worker);
                _launchOrder.Enqueue(worker);
            }

            worker.Thread.Start();

            WriteLog($"Створено потік ID={worker.Id}, тип={worker.Type}, потрібно ресурсів={worker.NeededResources}.");
            RefreshGrid();
            UpdateHeaderInfo();
        }

        private void WorkerProc(WorkerInfo worker)
        {
            while (!worker.StopRequested)
            {
                lock (_sync)
                {
                    worker.State = WorkerState.Requesting;
                    worker.ActionText = $"Запитує {worker.NeededResources} ресурс(и)";
                }

                RefreshGrid();

                lock (_sync)
                {
                    while (!worker.StopRequested && !CanAllocate(worker.NeededResources))
                    {
                        worker.State = WorkerState.Waiting;
                        worker.ActionText = $"Очікує ресурси ({worker.NeededResources}), вільно {FreeResources()}";
                        Monitor.Wait(_sync, 300);
                    }

                    if (worker.StopRequested)
                        break;

                    _usedResources += worker.NeededResources;
                    worker.HasResources = true;
                    worker.State = WorkerState.Running;
                    worker.ActionText = $"Отримав ресурси: {worker.NeededResources}";
                    worker.Progress = 0;

                    WriteLog($"Потік ID={worker.Id} почав роботу. Виділено {worker.NeededResources} ресурс(и).");
                }

                for (int step = 1; step <= 5; step++)
                {
                    if (worker.StopRequested)
                        break;

                    lock (_sync)
                    {
                        worker.State = WorkerState.Running;
                        worker.Progress = step * 20;
                        worker.ActionText = $"Виконує роботу: крок {step}/5";
                    }

                    RefreshGrid();
                    Thread.Sleep(700);
                }

                lock (_sync)
                {
                    if (worker.HasResources)
                    {
                        _usedResources -= worker.NeededResources;
                        if (_usedResources < 0)
                            _usedResources = 0;

                        worker.HasResources = false;
                    }

                    Monitor.PulseAll(_sync);

                    if (worker.StopRequested)
                        break;

                    worker.State = WorkerState.Paused;
                    worker.ActionText = "Звільнив ресурси, пауза перед новим циклом";
                    worker.Progress = 0;

                    WriteLog($"Потік ID={worker.Id} завершив цикл і звільнив {worker.NeededResources} ресурс(и).");
                }

                RefreshGrid();

                for (int i = 0; i < 4; i++)
                {
                    if (worker.StopRequested)
                        break;

                    Thread.Sleep(300);
                }
            }

            lock (_sync)
            {
                if (worker.HasResources)
                {
                    _usedResources -= worker.NeededResources;
                    if (_usedResources < 0)
                        _usedResources = 0;

                    worker.HasResources = false;
                }

                worker.State = WorkerState.Finished;
                worker.ActionText = "Завершений";
                worker.Progress = 0;

                Monitor.PulseAll(_sync);
            }

            WriteLog($"Потік ID={worker.Id} завершено.");
            RefreshGrid();
            UpdateHeaderInfo();
        }

        private void DeleteFirstWorker()
        {
            lock (_sync)
            {
                while (_launchOrder.Count > 0)
                {
                    var worker = _launchOrder.Peek();

                    if (worker.State == WorkerState.Finished)
                    {
                        _launchOrder.Dequeue();
                        continue;
                    }

                    _launchOrder.Dequeue();
                    worker.StopRequested = true;

                    if (worker.State != WorkerState.Finished)
                    {
                        worker.State = WorkerState.Deleting;
                        worker.ActionText = "Позначений на видалення";
                    }

                    Monitor.PulseAll(_sync);

                    WriteLog($"На видалення поставлено потік ID={worker.Id} у порядку запуску.");
                    RefreshGrid();
                    UpdateHeaderInfo();
                    return;
                }
            }

            WriteLog("Немає активних потоків для видалення.");
        }

        private bool CanAllocate(int needed)
        {
            return _usedResources + needed <= _maxResources;
        }

        private int FreeResources()
        {
            return _maxResources - _usedResources;
        }

        private void RefreshGrid()
        {
            if (_isClosing || IsDisposed || !IsHandleCreated)
                return;

            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(RefreshGrid));
                    return;
                }

                if (dgvThreads.IsDisposed || !dgvThreads.IsHandleCreated)
                    return;

                dgvThreads.Rows.Clear();

                List<WorkerInfo> snapshot;
                lock (_sync)
                {
                    snapshot = _workers.OrderBy(w => w.Id).ToList();
                }

                foreach (var worker in snapshot)
                {
                    int rowIndex = dgvThreads.Rows.Add(
                        worker.Id,
                        $"Тип {worker.Type}",
                        worker.NeededResources,
                        StateToText(worker.State),
                        worker.ActionText,
                        $"{worker.Progress}%",
                        worker.StartTime.ToString("HH:mm:ss")
                    );

                    var row = dgvThreads.Rows[rowIndex];

                    switch (worker.State)
                    {
                        case WorkerState.Running:
                            row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(220, 252, 231);
                            break;
                        case WorkerState.Waiting:
                            row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(254, 249, 195);
                            break;
                        case WorkerState.Deleting:
                            row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(254, 226, 226);
                            break;
                        case WorkerState.Paused:
                            row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(219, 234, 254);
                            break;
                        case WorkerState.Finished:
                            row.DefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(226, 232, 240);
                            break;
                    }
                }
            }
            catch (ObjectDisposedException)
            {
            }
            catch (InvalidOperationException)
            {
            }
        }

        private void UpdateHeaderInfo()
        {
            if (_isClosing || IsDisposed || !IsHandleCreated)
                return;

            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(new Action(UpdateHeaderInfo));
                    return;
                }

                List<WorkerInfo> snapshot;
                int used;
                int max;

                lock (_sync)
                {
                    snapshot = _workers.ToList();
                    used = _usedResources;
                    max = _maxResources;
                }

                int active = snapshot.Count(w => w.State != WorkerState.Finished);
                int running = snapshot.Count(w => w.State == WorkerState.Running);
                int waiting = snapshot.Count(w => w.State == WorkerState.Waiting);
                int deleting = snapshot.Count(w => w.State == WorkerState.Deleting);

                int type1 = snapshot.Count(w => w.Type == 1 && w.State != WorkerState.Finished);
                int type2 = snapshot.Count(w => w.Type == 2 && w.State != WorkerState.Finished);
                int type3 = snapshot.Count(w => w.Type == 3 && w.State != WorkerState.Finished);

                if (!lblResourcesInfo.IsDisposed) lblResourcesInfo.Text = $"Ресурси: {used} / {max}";
                if (!lblThreadsInfo.IsDisposed) lblThreadsInfo.Text = $"Потоки: {active}   Працює: {running}   Очікує: {waiting}   Видаляється: {deleting}";
                if (!lblTypesInfo.IsDisposed) lblTypesInfo.Text = $"Тип 1: {type1}   Тип 2: {type2}   Тип 3: {type3}";
                if (!toolStripStatusLabel1.IsDisposed) toolStripStatusLabel1.Text = "Стан системи оновлено";
            }
            catch (ObjectDisposedException)
            {
            }
            catch (InvalidOperationException)
            {
            }
        }

        private string StateToText(WorkerState state)
        {
            return state switch
            {
                WorkerState.New => "Новий",
                WorkerState.Requesting => "Запит",
                WorkerState.Waiting => "Очікує",
                WorkerState.Running => "Працює",
                WorkerState.Paused => "Пауза",
                WorkerState.Deleting => "Видаляється",
                WorkerState.Finished => "Завершений",
                _ => "-"
            };
        }

        private void WriteLog(string text)
        {
            if (_isClosing || IsDisposed || !IsHandleCreated)
                return;

            try
            {
                if (rtbLog.IsDisposed || !rtbLog.IsHandleCreated)
                    return;

                if (rtbLog.InvokeRequired)
                {
                    rtbLog.BeginInvoke(new Action(() =>
                    {
                        if (_isClosing || IsDisposed || !IsHandleCreated)
                            return;

                        if (rtbLog.IsDisposed || !rtbLog.IsHandleCreated)
                            return;

                        rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {text}{Environment.NewLine}");
                        rtbLog.ScrollToCaret();
                    }));
                }
                else
                {
                    rtbLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {text}{Environment.NewLine}");
                    rtbLog.ScrollToCaret();
                }
            }
            catch (ObjectDisposedException)
            {
            }
            catch (InvalidOperationException)
            {
            }
        }

        public class WorkerInfo
        {
            public int Id { get; set; }
            public int Type { get; set; }
            public int NeededResources { get; set; }
            public WorkerState State { get; set; }
            public string ActionText { get; set; } = "";
            public int Progress { get; set; }
            public DateTime StartTime { get; set; }
            public Thread Thread { get; set; }
            public bool StopRequested { get; set; }
            public bool HasResources { get; set; }
        }

        public enum WorkerState
        {
            New,
            Requesting,
            Waiting,
            Running,
            Paused,
            Deleting,
            Finished
        }
    }
}