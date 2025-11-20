using System;
using System.Runtime.InteropServices;
using System.Text;

namespace WuWaTPL.ProcessControllerService.Utils
{
	// Token: 0x02000006 RID: 6
	public static class Win32
	{
		// Token: 0x06000015 RID: 21
		[DllImport("user32.dll")]
		private static extern bool EnumWindows(Win32.EnumWindowsProc lpEnumFunc, IntPtr lParam);

		// Token: 0x06000016 RID: 22
		[DllImport("user32.dll")]
		private static extern bool IsWindowVisible(IntPtr hWnd);

		// Token: 0x06000017 RID: 23
		[DllImport("user32.dll", SetLastError = true)]
		private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

		// Token: 0x06000018 RID: 24
		[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern int GetWindowTextLength(IntPtr hWnd);

		// Token: 0x06000019 RID: 25
		[DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

		// Token: 0x0600001A RID: 26 RVA: 0x000023CB File Offset: 0x000005CB
		public static bool ProcessHasVisibleWindow(int pid)
		{
			bool found = false;
			Win32.EnumWindows(delegate(IntPtr hWnd, IntPtr lParam)
			{
				if (!Win32.IsWindowVisible(hWnd))
				{
					return true;
				}
				uint num;
				Win32.GetWindowThreadProcessId(hWnd, out num);
				if (num == (uint)pid)
				{
					Win32.GetWindowTextLength(hWnd);
					found = true;
					return false;
				}
				return true;
			}, IntPtr.Zero);
			return found;
		}

		// Token: 0x0200000A RID: 10
		// (Invoke) Token: 0x06000024 RID: 36
		private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
	}
}
