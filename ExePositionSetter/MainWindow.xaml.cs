using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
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
using System.Threading;
using System.Diagnostics;

namespace ExePositionSetter
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        // 导入Windows API函数用于设置窗口位置
        [DllImport("user32.dll")]
        static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        // SetWindowPos的参数常量
        const uint SWP_NOSIZE = 0x0001; // 不改变窗口大小
        const uint SWP_NOZORDER = 0x0004; // 不改变窗口Z序
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            /*代码说明：
            首先通过 DllImport 导入了 Windows API 的 SetWindowPos 函数，该函数用于设置窗口的位置和大小。
            核心参数说明：
            windowX 和 windowY 分别是窗口左上角的 X 和 Y 坐标
            SWP_NOSIZE 标志确保不改变窗口的原始大小
            SWP_NOZORDER 标志确保不改变窗口的 Z 轴顺序
            由于程序启动和窗口创建有一定延迟，代码中使用了：
            WaitForInputIdle() 等待程序进入空闲状态
            额外的 Thread.Sleep(500) 确保窗口已经创建（根据不同程序可能需要调整时间）
            如果需要同时调整窗口大小，可以移除 SWP_NOSIZE 标志，并指定宽度和高度值（替换代码中的两个 0）。*/
            // 第三方exe路径
            string exePath = @"C:\Base64ToPDFJPG.exe";
            // 要设置的窗口位置坐标（x, y）
            int windowX = 0;  // 距离屏幕左边的像素
            int windowY = 600;  // 距离屏幕顶部的像素

            try
            {
                // 启动进程
                Process process = new Process();
                process.StartInfo.FileName = exePath;
                process.Start();

                // 等待窗口创建（不同程序需要的时间不同，可能需要调整）
                process.WaitForInputIdle();
                Thread.Sleep(500); // 额外等待，确保窗口已创建

                // 设置窗口位置
                bool result = SetWindowPos(
                    process.MainWindowHandle,
                    IntPtr.Zero,
                    windowX,
                    windowY,
                    0, 0,  // 宽度和高度设为0，配合SWP_NOSIZE使用
                    SWP_NOSIZE | SWP_NOZORDER
                );

                if (result)
                {
                    Console.WriteLine($"窗口已移动到坐标: ({windowX}, {windowY})");
                }
                else
                {
                    Console.WriteLine("设置窗口位置失败");
                }

                // 等待进程结束
                process.WaitForExit();
                Console.WriteLine($"程序已退出，退出代码: {process.ExitCode}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"发生错误: {ex.Message}");
            }
        }
    }

}
