using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using WuWaTPL.ProcessControllerService.Utils;

namespace WuWaTPL.ProcessControllerService
{
	// Token: 0x02000003 RID: 3
	internal class ProcessAccompanist
	{
		// Token: 0x06000003 RID: 3 RVA: 0x00002124 File Offset: 0x00000324
		public ProcessAccompanist(int processId, int interval, int deferment)
		{
			this.targetProcessId = processId;
			this.pollingInterval = interval;
			this.loopDeferment = deferment;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x00002144 File Offset: 0x00000344
		public async Task Start()
		{
			this.cancellationTokenSource = new CancellationTokenSource();
			Console.WriteLine(string.Format("Loop deferment ({0}ms)", this.loopDeferment));
			await Task.Delay(this.loopDeferment, this.cancellationTokenSource.Token);
			Console.WriteLine("Starting the monitoring cycle");
			while (!this.cancellationTokenSource.IsCancellationRequested)
			{
				try
				{
					this.CheckProcess();
				}
				catch (Exception ex)
				{
					Console.WriteLine(string.Format("Monitor loop exception: {0}", ex));
				}
				await Task.Delay(this.pollingInterval, this.cancellationTokenSource.Token);
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002187 File Offset: 0x00000387
		public void Stop()
		{
			this.cancellationTokenSource.Cancel();
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002194 File Offset: 0x00000394
		private void CheckProcess()
		{
			Process processById;
			try
			{
				processById = Process.GetProcessById(this.targetProcessId);
			}
			catch (ArgumentException)
			{
				Console.WriteLine(string.Format("Target PID {0} not found. Stopping service.", this.targetProcessId));
				this.Stop();
				return;
			}
			if (processById.HasExited)
			{
				Console.WriteLine(string.Format("Target PID {0} has already exited. Stopping service.", this.targetProcessId));
				this.Stop();
				return;
			}
			if (!Win32.ProcessHasVisibleWindow(this.targetProcessId))
			{
				Console.WriteLine(string.Format("PID {0} has no visible window. Attempting to kill.", this.targetProcessId));
				try
				{
					processById.Kill();
					if (!processById.WaitForExit(5000))
					{
						Console.WriteLine(string.Format("PID {0} did not exit after 5 seconds.", this.targetProcessId));
					}
					else
					{
						Console.WriteLine(string.Format("PID {0} killed successfully.", this.targetProcessId));
					}
				}
				catch (Exception ex)
				{
					Console.WriteLine(string.Format("Failed to kill PID {0}: {1}", this.targetProcessId, ex.Message));
				}
				this.Stop();
				return;
			}
		}

		// Token: 0x04000001 RID: 1
		private int targetProcessId;

		// Token: 0x04000002 RID: 2
		private int pollingInterval;

		// Token: 0x04000003 RID: 3
		private int loopDeferment;

		// Token: 0x04000004 RID: 4
		private CancellationTokenSource cancellationTokenSource;
	}
}
