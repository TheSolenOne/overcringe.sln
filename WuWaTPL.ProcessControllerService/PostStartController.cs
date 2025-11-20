using System;
using System.Diagnostics;
using System.IO;

namespace WuWaTPL.ProcessControllerService
{
	// Token: 0x02000002 RID: 2
	internal static class PostStartController
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002048 File Offset: 0x00000248
		public static void Start(string path, string arguments)
		{
			if (!PostStartController.CheckProgramActivity(path))
			{
				Console.WriteLine("Launch " + path);
				Process.Start(path, arguments);
				return;
			}
			Console.WriteLine("Already running: " + path);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000207C File Offset: 0x0000027C
		private static bool CheckProgramActivity(string path)
		{
			bool flag;
			try
			{
				Process[] processesByName = Process.GetProcessesByName(Path.GetFileNameWithoutExtension(path));
				if (processesByName == null || processesByName.Length == 0)
				{
					flag = false;
				}
				else
				{
					foreach (Process process in processesByName)
					{
						try
						{
							ProcessModule mainModule = process.MainModule;
							string text = ((mainModule != null) ? mainModule.FileName : null);
							if (!string.IsNullOrEmpty(text))
							{
								string fullPath = Path.GetFullPath(text);
								string fullPath2 = Path.GetFullPath(path);
								if (string.Equals(fullPath, fullPath2, StringComparison.OrdinalIgnoreCase))
								{
									return true;
								}
							}
						}
						catch
						{
							return true;
						}
					}
					flag = processesByName.Length != 0;
				}
			}
			catch
			{
				flag = false;
			}
			return flag;
		}
	}
}
