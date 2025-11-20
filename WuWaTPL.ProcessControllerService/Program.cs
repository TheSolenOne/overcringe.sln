using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommandLine;

namespace WuWaTPL.ProcessControllerService
{
	// Token: 0x02000005 RID: 5
	internal class Program
	{
		// Token: 0x06000012 RID: 18 RVA: 0x0000231C File Offset: 0x0000051C
		public static void Main(string[] args)
		{
			Parser.Default.ParseArguments<ServiceOptions>(args).WithParsed(delegate(ServiceOptions options)
			{
				Program.InitializeProcessAccompanist(options).GetAwaiter().GetResult();
				if (options.PostStartPath != null)
				{
					PostStartController.Start(options.PostStartPath, options.PostStartArgument);
				}
			}).WithNotParsed(delegate(IEnumerable<Error> errors)
			{
				Console.WriteLine("Failed to parse command-line arguments. Stopping service. ");
				Environment.Exit(-1);
			});
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002380 File Offset: 0x00000580
		private static async Task InitializeProcessAccompanist(ServiceOptions options)
		{
			ProcessAccompanist processAccompanist = new ProcessAccompanist(options.ProcessId, options.Interval, options.Deferment);
			try
			{
				await processAccompanist.Start();
			}
			catch (TaskCanceledException)
			{
				Console.WriteLine("The monitoring cycle is complete");
			}
		}
	}
}
