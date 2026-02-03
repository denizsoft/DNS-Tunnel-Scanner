using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DnsClient;

namespace DnsTunnelScanner
{

    public partial class Form1 : Form
    {
        private CancellationTokenSource _cts;
        private ManualResetEventSlim _pauseEvent;
        private string _selectedFilePath = "";
        private bool _isScanning = false;
        private bool _isPaused = false;

        private List<string> _allLoadedIps = new List<string>();
        // استفاده از ConcurrentDictionary برای سرعت بالاتر در چک کردن تکراری‌ها
        private ConcurrentDictionary<string, byte> _processedIps = new ConcurrentDictionary<string, byte>();

        // آمارها
        private int _totalIps = 0;
        private int _checkedCount = 0;
        private int _successCount = 0;
        private int _failCount = 0;

        private ConcurrentQueue<ScanResult> _logQueue = new ConcurrentQueue<ScanResult>();

        private int _expandedWidth;
        private int _collapsedWidth;

        public Form1()
        {
            InitializeComponent();
            SetupDataGridView();

            // --- تنظیمات تغییر سایز ---
            // 1. عرض فعلی فرم (که در دیزاینر ساختید) را به عنوان عرض کامل ذخیره می‌کنیم
            _expandedWidth = this.Width;

            // 2. عرض حالت بسته را تعیین می‌کنیم
            // نکته: این عدد 520 را باید بر اساس طراحی خودتان تنظیم کنید
            // عددی را بگذارید که دقیقا بعد از دکمه Pause Scan فرم تمام شود
            _collapsedWidth = 510;

            // 3. در ابتدا فرم را کوچک می‌کنیم تا لاگ‌ها دیده نشوند
            this.Width = _collapsedWidth;
            btnShowLogs.Text = "Show Logs"; // متن پیش‌فرض دکمه

            // *** این خط مشکل اسکرول را حل می‌کند ***
            rtbLog.HideSelection = false;

            uiUpdateTimer.Interval = 100; // آپدیت هر 100 میلی ثانیه
            uiUpdateTimer.Tick += UiUpdateTimer_Tick;

            btnPause.Enabled = false;
        }

        private void SetupDataGridView()
        {
            dgvDnsList.Columns.Clear();

            dgvDnsList.Columns.Add("colIp", "DNS IP");

            // تعریف ستون زمان با نوع عددی (برای سورت صحیح)
            var timeCol = new DataGridViewTextBoxColumn();
            timeCol.Name = "colTime";
            timeCol.HeaderText = "Time (ms)";
            timeCol.ValueType = typeof(long); // حیاتی برای سورت عددی
            dgvDnsList.Columns.Add(timeCol);

            dgvDnsList.Columns.Add("colStatus", "Detail");

            dgvDnsList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // جلوگیری از پرپر زدن
            typeof(DataGridView).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.SetProperty,
                null, dgvDnsList, new object[] { true });
        }

        // --- آپدیت UI (تایمر) ---
        private void UiUpdateTimer_Tick(object sender, EventArgs e)
        {
            lblTotal.Text = $"Total: {_totalIps}";
            lblChecked.Text = $"Checked: {_checkedCount}";
            lblSuccess.Text = $"Found: {_successCount}";
            lblFail.Text = $"Failed: {_failCount}";
            progressBar1.Value = Math.Min(_checkedCount, progressBar1.Maximum);

            // برداشتن لاگ‌ها از صف (حداکثر 100 تا در هر تیک تایمر برای جلوگیری از لگ)
            int batchCount = 0;
            while (batchCount < 100 && _logQueue.TryDequeue(out ScanResult result))
            {
                AppendLog(result);
                if (result.IsSuccess)
                {
                    AddToGrid(result);
                }
                batchCount++;
            }
        }

        private void AppendLog(ScanResult result)
        {
            // فقط لاگ های مهم یا خطاها را بنویسیم که باکس پر نشود؟
            // فعلا همه را می‌نویسیم اما با BeginInvoke
            string text = $"[Th-{result.ThreadId}] {result.Ip} -> {result.StatusMessage}\n";
            AppendColoredText(text, result.LogColor);
        }
        private void AppendColoredText(string text, Color color)
        {
            if (rtbLog.InvokeRequired)
            {
                rtbLog.BeginInvoke(new Action(() =>
                {
                    if (rtbLog.IsDisposed) return;

                    // 1. نگه داشتن مکان فعلی برای جلوگیری از پرش (اختیاری)
                    // اما برای اتو-اسکرول ما میخواهیم حتما به ته برود:

                    rtbLog.SelectionStart = rtbLog.TextLength;
                    rtbLog.SelectionLength = 0;
                    rtbLog.SelectionColor = color;

                    // 2. اضافه کردن متن
                    rtbLog.AppendText(text);

                    // 3. جلوگیری از پر شدن حافظه (پاک کردن قدیمی‌ها)
                    if (rtbLog.TextLength > 100000)
                    {
                        rtbLog.Clear();
                    }

                    // 4. اسکرول اجباری به مکان‌نما (که الان در انتهاست)
                    rtbLog.ScrollToCaret();
                }));
            }
            else
            {
                // حالت عادی (بدون ترد)
                rtbLog.SelectionStart = rtbLog.TextLength;
                rtbLog.SelectionLength = 0;
                rtbLog.SelectionColor = color;
                rtbLog.AppendText(text);
                rtbLog.ScrollToCaret();
            }
        }
        private void AddToGrid(ScanResult result)
        {
            int idx = dgvDnsList.Rows.Add(result.Ip, result.ResponseTime, result.StatusMessage);
            var row = dgvDnsList.Rows[idx];

            if (result.ResponseTime < 350) row.DefaultCellStyle.BackColor = Color.LightGreen;
            else if (result.ResponseTime < 700) row.DefaultCellStyle.BackColor = Color.LightBlue;
            else row.DefaultCellStyle.BackColor = Color.LightYellow;
        }

        // --- دکمه Start / Stop ---
        private async void btnStartStop_Click(object sender, EventArgs e)
        {
            if (_isScanning)
            {
                // درخواست توقف
                btnStartStop.Enabled = false; // غیرفعال موقت تا استاپ کامل شود
                StopScan();
            }
            else
            {
                await StartScan();
            }
        }

        // --- Start Scan Logic ---
        private async Task StartScan()
        {
            if (string.IsNullOrEmpty(_selectedFilePath))
            {
                MessageBox.Show("Select File First!"); return;
            }

            _isScanning = true;
            _isPaused = false;

            // UI Setup
            btnStartStop.Text = "Stop Scan";
            btnPause.Enabled = true;
            btnPause.Text = "Pause";
            btnBrowse.Enabled = false;
            chkRandom.Enabled = false;
            numRandomCount.Enabled = false;

            rtbLog.Clear();
            dgvDnsList.Rows.Clear();

            _checkedCount = 0; _successCount = 0; _failCount = 0;
            _processedIps.Clear();

            int timeoutMs = (int)numTimeout.Value;
            int maxParallelism = (int)numParallelism.Value;
            string domain = txtDomain.Text.Trim();
            bool useRandom = chkRandom.Checked;
            int randomLimit = (int)numRandomCount.Value;

            // Load IPs (Async)
            AppendColoredText(">>> Loading IPs...\n", Color.Black);
            _allLoadedIps = await Task.Run(() => LoadIpsFromFile(_selectedFilePath, useRandom, randomLimit));
            _totalIps = _allLoadedIps.Count;

            if (_totalIps == 0)
            {
                StopScan();
                MessageBox.Show("No IPs found.");
                return;
            }

            lblTotal.Text = $"Total: {_totalIps}";
            progressBar1.Maximum = _totalIps;
            progressBar1.Value = 0;

            uiUpdateTimer.Start();

            _cts = new CancellationTokenSource();
            _pauseEvent = new ManualResetEventSlim(true); // Start as unpaused
            var token = _cts.Token;

            // Main Scanning Task
            try
            {
                await Task.Run(() =>
                {
                    Parallel.ForEach(_allLoadedIps, new ParallelOptions
                    {
                        MaxDegreeOfParallelism = maxParallelism,
                        CancellationToken = token
                    }, (ip) =>
                    {
                        try
                        {
                            // 1. Pause Check (اینجا جایی است که ارور میداد)
                            // وقتی کنسل شود، Wait ارور میدهد که ما آن را میگیریم
                            _pauseEvent.Wait(token);

                            // 2. Cancellation Check
                            if (token.IsCancellationRequested) return;

                            // Mark as processed
                            _processedIps.TryAdd(ip, 0);

                            // 3. Check DNS
                            var result = CheckDnsDetailed(ip, domain, timeoutMs);

                            // Update stats safely
                            Interlocked.Increment(ref _checkedCount);
                            if (result.IsSuccess) Interlocked.Increment(ref _successCount);
                            else Interlocked.Increment(ref _failCount);

                            _logQueue.Enqueue(result);
                        }
                        catch (OperationCanceledException)
                        {
                            // این خطا یعنی کاربر استاپ را زده در حالی که پاز بوده
                            // هیچ کاری نکنیم، فقط از حلقه خارج شویم
                            return;
                        }
                        catch (Exception ex)
                        {
                            // سایر خطاهای عجیب
                        }
                    });
                }, token);

                if (!_cts.IsCancellationRequested)
                {
                    AppendColoredText("\n>>> Scan Completed.\n", Color.Blue);
                    // *** دستور مرتب‌سازی خودکار (از کوچک به بزرگ) ***
                    this.Invoke(new Action(() =>
                    {
                        dgvDnsList.Sort(dgvDnsList.Columns["colTime"], System.ComponentModel.ListSortDirection.Ascending);
                    }));
        
                }
            }
            catch (OperationCanceledException)
            {
                AppendColoredText("\n>>> Scan Stopped by User.\n", Color.Red);
            }
            finally
            {
                StopScan();
            }
        }

        private void StopScan()
        {
            // 1. سیگنال کنسل را بفرست
            _cts?.Cancel();

            // 2. اگر در حالت Pause هستیم، قفل را باز کن تا تردها آزاد شوند و بفهمند کنسل شده
            _pauseEvent?.Set();

            uiUpdateTimer.Stop();
            _isScanning = false;

            // بازگرداندن دکمه‌ها به حالت اول با BeginInvoke (ضد فریز)
            if (!this.IsDisposed)
            {
                this.BeginInvoke(new Action(() =>
                {
                    btnStartStop.Text = "Start Scan";
                    btnStartStop.Enabled = true;
                    btnPause.Enabled = false;
                    btnBrowse.Enabled = true;
                    chkRandom.Enabled = true;
                    numRandomCount.Enabled = true;
                }));
            }
        }

        // --- اسکنر دقیق ---
        //private ScanResult CheckDnsDetailed(string ipStr, string domain, int timeout)
        //{
        //    var finalResult = new ScanResult
        //    {
        //        Ip = ipStr,
        //        ThreadId = Thread.CurrentThread.ManagedThreadId,
        //        IsSuccess = false
        //    };

        //    try
        //    {
        //        var ip = IPAddress.Parse(ipStr);
        //        var options = new LookupClientOptions(new IPEndPoint(ip, 53))
        //        {
        //            UseCache = false,
        //            Recursion = true,
        //            Retries = 0,
        //            ThrowDnsErrors = false,
        //            Timeout = TimeSpan.FromMilliseconds(timeout)
        //        };

        //        var client = new LookupClient(options);
        //        var sw = Stopwatch.StartNew();

        //        var queryResult = client.Query(domain, QueryType.A);
        //        sw.Stop();

        //        finalResult.ResponseTime = sw.ElapsedMilliseconds;

        //        // --- منطق جدید رنگ‌بندی ---

        //        if (sw.ElapsedMilliseconds > timeout)
        //        {
        //            finalResult.StatusMessage = "TIMEOUT";
        //            finalResult.LogColor = Color.Gray; // خاکستری (کم اهمیت)
        //        }
        //        else if (queryResult == null)
        //        {
        //            finalResult.StatusMessage = "NULL Response";
        //            finalResult.LogColor = Color.Red; // قرمز (خطا)
        //        }
        //        else if (queryResult.Header.ResponseCode != DnsHeaderResponseCode.NoError)
        //        {
        //            // اینجا شامل NotExistentDomain, Refused, ServFail و ... می‌شود
        //            finalResult.StatusMessage = $"{queryResult.Header.ResponseCode}";

        //            // قبلا Orange بود که خوانده نمی‌شد، الان قرمز شد
        //            finalResult.LogColor = Color.Red;
        //        }
        //        else if (queryResult.Answers.Count > 0)
        //        {
        //            // موفقیت کامل
        //            finalResult.StatusMessage = "OK (Found)";
        //            finalResult.IsSuccess = true;
        //            finalResult.LogColor = Color.DarkGreen; // سبز پررنگ (بسیار خوانا)
        //        }
        //        else
        //        {
        //            // سرور سالم است اما جوابی برای دامنه نداشت
        //            finalResult.StatusMessage = "No Answer";
        //            finalResult.LogColor = Color.SaddleBrown; // قهوه‌ای (به جای طلایی کم‌رنگ)
        //        }
        //    }
        //    catch
        //    {
        //        finalResult.ResponseTime = -1;
        //        finalResult.StatusMessage = "Connection Err";
        //        finalResult.LogColor = Color.DarkGray;
        //    }

        //    return finalResult;
        //}

        // --- 1. اصلاح تابع اسکن برای پشتیبانی از تانل (Random Subdomain) ---
        //private ScanResult CheckDnsDetailed(string ipStr, string domain, int timeout)
        //{
        //    var finalResult = new ScanResult
        //    {
        //        Ip = ipStr,
        //        ThreadId = Thread.CurrentThread.ManagedThreadId,
        //        IsSuccess = false
        //    };

        //    try
        //    {
        //        var ip = IPAddress.Parse(ipStr);
        //        var options = new LookupClientOptions(new IPEndPoint(ip, 53))
        //        {
        //            UseCache = false,
        //            Recursion = true,
        //            Retries = 0,
        //            ThrowDnsErrors = false,
        //            Timeout = TimeSpan.FromMilliseconds(timeout)
        //        };

        //        var client = new LookupClient(options);

        //        // *** تغییر مهم: ساخت ساب‌دامنه رندوم ***
        //        // این کار باعث می‌شود 8.8.8.8 مجبور شود واقعا به سرور تانل شما وصل شود
        //        // مثال: x7y2z9.s.sorza.ir
        //        string randomPrefix = Guid.NewGuid().ToString("N").Substring(0, 6);
        //        string targetDomain = $"{randomPrefix}.{domain}";

        //        var sw = Stopwatch.StartNew();

        //        // کوئری را برای ساب‌دامنه رندوم می‌فرستیم
        //        var queryResult = client.Query(targetDomain, QueryType.A);
        //        sw.Stop();

        //        finalResult.ResponseTime = sw.ElapsedMilliseconds;

        //        if (sw.ElapsedMilliseconds > timeout)
        //        {
        //            finalResult.StatusMessage = "TIMEOUT";
        //            finalResult.LogColor = Color.Gray;
        //        }
        //        else if (queryResult == null)
        //        {
        //            finalResult.StatusMessage = "NULL Response";
        //            finalResult.LogColor = Color.Red;
        //        }
        //        else if (queryResult.Header.ResponseCode != DnsHeaderResponseCode.NoError)
        //        {
        //            // اگر سرور تانل درست کانفیگ شده باشد، باید به ساب‌دامنه رندوم جواب دهد
        //            // حتی اگر جواب فیک باشد، نباید ارور NXDOMAIN بدهد
        //            finalResult.StatusMessage = $"{queryResult.Header.ResponseCode}";
        //            finalResult.LogColor = Color.Red;
        //        }
        //        // بررسی می‌کنیم آیا پاسخی در Answers یا Authority وجود دارد
        //        // تانل‌ها گاهی جواب را در A Record برمی‌گردانند، گاهی فقط هدر NoError می‌دهند
        //        else if (queryResult.Answers.Count > 0)
        //        {
        //            finalResult.StatusMessage = "OK (Found)";
        //            finalResult.IsSuccess = true;
        //            finalResult.LogColor = Color.DarkGreen;
        //        }
        //        else
        //        {
        //            // برخی تانل‌ها IP برنمی‌گردانند اما NoError می‌دهند
        //            // اگر کد NoError است ولی Answer خالی است، شاید برای تانل کافی باشد
        //            // اما برای اطمینان معمولا باید IP برگردد. 
        //            // اگر SlipStream شما IP برمی‌گرداند، این بخش یعنی شکست.
        //            finalResult.StatusMessage = "No Answer (Empty)";
        //            finalResult.LogColor = Color.SaddleBrown;
        //        }
        //    }
        //    catch
        //    {
        //        finalResult.ResponseTime = -1;
        //        finalResult.StatusMessage = "Connection Err";
        //        finalResult.LogColor = Color.DarkGray;
        //    }

        //    return finalResult;
        //}
        // --- لود کردن IP (همراه با قابلیت Random) ---

        // --- تابع اسکن هوشمند (اصلاح شده برای تانلینگ) ---
        private ScanResult CheckDnsDetailed(string ipStr, string domain, int timeout)
        {
            var finalResult = new ScanResult
            {
                Ip = ipStr,
                ThreadId = Thread.CurrentThread.ManagedThreadId,
                IsSuccess = false
            };

            try
            {
                var ip = IPAddress.Parse(ipStr);
                // تنظیمات کلاینت
                var options = new LookupClientOptions(new IPEndPoint(ip, 53))
                {
                    UseCache = false,
                    Recursion = true,
                    Retries = 0,
                    ThrowDnsErrors = false, // خطا نده، بگذار نتیجه را بررسی کنیم
                    Timeout = TimeSpan.FromMilliseconds(timeout)
                };

                var client = new LookupClient(options);

                // تولید ساب‌دامنه رندوم برای جلوگیری از کش شدن و تست واقعی
                string randomPrefix = Guid.NewGuid().ToString("N").Substring(0, 6);
                string targetDomain = $"{randomPrefix}.{domain}";

                var sw = Stopwatch.StartNew();
                // ارسال درخواست
                var queryResult = client.Query(targetDomain, QueryType.A);
                sw.Stop();

                finalResult.ResponseTime = sw.ElapsedMilliseconds;

                // --- تحلیل نتایج ---

                if (sw.ElapsedMilliseconds > timeout)
                {
                    finalResult.StatusMessage = "TIMEOUT";
                    finalResult.LogColor = Color.Gray;
                }
                else if (queryResult == null)
                {
                    finalResult.StatusMessage = "NULL Response";
                    finalResult.LogColor = Color.Red;
                }
                else
                {
                    // بررسی کدهای پاسخ
                    var responseCode = queryResult.Header.ResponseCode;

                    if (responseCode == DnsHeaderResponseCode.NoError)
                    {
                        // عالی: سرور IP برگرداند (پاسخ استاندارد)
                        finalResult.StatusMessage = "OK (Resolved)";
                        finalResult.IsSuccess = true;
                        finalResult.LogColor = Color.DarkGreen;
                    }
                    else if (responseCode == DnsHeaderResponseCode.NotExistentDomain)
                    {
                        // *** نکته مهم برای تانلینگ ***
                        // اگر NXDOMAIN گرفتیم، یعنی DNS درخواست را به سرور اصلی رسانده
                        // و سرور اصلی (SlipStream) گفته "این اسم رندوم را نمی‌شناسم".
                        // این یعنی ارتباط با سرور شما برقرار است و DNS فیلتر نیست.

                        finalResult.StatusMessage = "Tunnel Alive (NX)";
                        finalResult.IsSuccess = true; // این را موفقیت حساب می‌کنیم
                        finalResult.LogColor = Color.Green; // سبز
                    }
                    else if (responseCode == DnsHeaderResponseCode.ServerFailure)
                    {
                        // این معمولا یعنی DNS نتوانست به سرور شما وصل شود (فیلتر یا خرابی)
                        finalResult.StatusMessage = "ServFail (Blocked?)";
                        finalResult.LogColor = Color.OrangeRed;
                    }
                    else if (responseCode == DnsHeaderResponseCode.Refused)
                    {
                        // این یعنی خود DNS کلاً اجازه استفاده نمی‌دهد
                        finalResult.StatusMessage = "Refused";
                        finalResult.LogColor = Color.Red;
                    }
                    else
                    {
                        finalResult.StatusMessage = $"{responseCode}";
                        finalResult.LogColor = Color.Red;
                    }
                }
            }
            catch (Exception)
            {
                finalResult.ResponseTime = -1;
                finalResult.StatusMessage = "Connect Err";
                finalResult.LogColor = Color.DarkGray;
            }

            return finalResult;
        }
        private List<string> LoadIpsFromFile(string path, bool useRandom, int randomLimit)
        {
            var finalIpList = new List<string>();
            var lines = File.ReadAllLines(path);
            var rnd = new Random();

            foreach (var line in lines)
            {
                string cleanLine = line.Trim();
                if (string.IsNullOrWhiteSpace(cleanLine)) continue;

                if (cleanLine.Contains("/"))
                {
                    try
                    {
                        // لاگ زدن (با BeginInvoke برای جلوگیری از کرش ترد)
                        if (rtbLog.IsHandleCreated)
                        {
                            rtbLog.BeginInvoke(new Action(() =>
                                rtbLog.AppendText($"Reading CIDR: {cleanLine}...\n")));
                        }

                        var ipsInRange = GetIpsFromCidr(cleanLine);
                        var count = ipsInRange.Count;

                        if (useRandom && count > randomLimit)
                        {
                            // انتخاب رندوم بدون تکرار
                            var selectedSet = new HashSet<string>();
                            while (selectedSet.Count < randomLimit)
                            {
                                selectedSet.Add(ipsInRange[rnd.Next(0, count)]);
                            }
                            finalIpList.AddRange(selectedSet);
                        }
                        else
                        {
                            finalIpList.AddRange(ipsInRange);
                        }
                    }
                    catch { }
                }
                else
                {
                    if (IPAddress.TryParse(cleanLine, out _)) finalIpList.Add(cleanLine);
                }
            }
            return finalIpList;
        }

        // --- توابع کمکی CIDR (بدون محدودیت تعداد) ---
        private List<string> GetIpsFromCidr(string cidr)
        {
            var result = new List<string>();
            var parts = cidr.Split('/');
            if (parts.Length != 2) return result;

            string baseIp = parts[0];
            if (!int.TryParse(parts[1], out int maskBits)) return result;

            uint ipNum = IpToUint(IPAddress.Parse(baseIp));
            double count = Math.Pow(2, 32 - maskBits);

            // هشدار: برداشتن محدودیت ممکن است رم زیادی مصرف کند
            // اگر سیستم شما رم کافی (16GB+) دارد مشکلی نیست
            // خط محدودیت قبلی را حذف کردم:
            // if(count > 200000) count = 200000; 

            for (uint i = 0; i < count; i++)
            {
                result.Add(UintToIp(ipNum + i));
            }
            return result;
        }

        private uint IpToUint(IPAddress ipAddress)
        {
            byte[] bytes = ipAddress.GetAddressBytes();
            if (BitConverter.IsLittleEndian) Array.Reverse(bytes);
            return BitConverter.ToUInt32(bytes, 0);
        }

        private string UintToIp(uint ipNum)
        {
            byte[] bytes = BitConverter.GetBytes(ipNum);
            if (BitConverter.IsLittleEndian) Array.Reverse(bytes);
            return new IPAddress(bytes).ToString();
        }


        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Files|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    _selectedFilePath = ofd.FileName;
                    btnBrowse.Text = Path.GetFileName(_selectedFilePath);
                }
            }
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            if (!_isScanning) return;

            if (_isPaused)
            {
                // Resume
                _isPaused = false;
                btnPause.Text = "Pause";
                _pauseEvent.Set();
                AppendColoredText(">>> Resumed.\n", Color.Blue);
            }
            else
            {
                // Pause
                _isPaused = true;
                btnPause.Text = "Resume";
                _pauseEvent.Reset();
                AppendColoredText(">>> Paused.\n", Color.Blue);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            dgvDnsList.Rows.Clear();
            rtbLog.Clear();
            _checkedCount = 0; _successCount = 0; _failCount = 0;
            lblTotal.Text = "Total: 0";
            _allLoadedIps.Clear();
            _processedIps.Clear();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dgvDnsList.Rows.Count == 0) return;

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Text File|*.txt";
                sfd.FileName = "Sorted_Scan_Results.txt";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    using (StreamWriter sw = new StreamWriter(sfd.FileName))
                    {
                        // نوشتن هدر (اختیاری)
                        // sw.WriteLine("IP - Time - Details");

                        foreach (DataGridViewRow row in dgvDnsList.Rows)
                        {
                            // چک کردن برای جلوگیری از خطای ردیف خالی
                            if (row.Cells["colIp"].Value != null)
                            {
                                string ip = row.Cells["colIp"].Value.ToString();
                                string time = row.Cells["colTime"].Value.ToString();
                                string detail = row.Cells["colStatus"].Value?.ToString() ?? "";

                                // فرمت درخواستی: ip - time - details
                                string line = $"{ip} - {time} - {detail}";
                                sw.WriteLine(line);
                            }
                        }
                    }
                    MessageBox.Show("Saved successfully with format: IP - Time - Details");
                }
            }
        }

        private void btnSaveProject_Click(object sender, EventArgs e)
        {
            // ذخیره باقی‌مانده‌ها
            if (_allLoadedIps.Count == 0) return;

            // اجبار به Pause برای جلوگیری از تغییر لیست حین ذخیره
            bool wasPaused = _isPaused;
            if (_isScanning && !wasPaused) btnPause_Click(null, null);

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.FileName = $"Remaining_{DateTime.Now:HHmm}.txt";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    // پیدا کردن ای‌پی‌هایی که در _processedIps نیستند
                    var remaining = _allLoadedIps.Where(ip => !_processedIps.ContainsKey(ip)).ToList();
                    File.WriteAllLines(sfd.FileName, remaining);
                    MessageBox.Show($"Saved {remaining.Count} IPs.");
                }
            }
        }

        private void btnShowLogs_Click(object sender, EventArgs e)
        {
            // اگر عرض فرم بزرگتر از حالت بسته بود، یعنی الان باز است -> باید بسته شود
            if (this.Width > _collapsedWidth)
            {
                this.Width = _collapsedWidth;
                btnShowLogs.Text = "Show Logs";
            }
            else
            {
                // در غیر این صورت -> باید باز شود
                this.Width = _expandedWidth;
                btnShowLogs.Text = "Hide Logs";
            }
        }
    }
}