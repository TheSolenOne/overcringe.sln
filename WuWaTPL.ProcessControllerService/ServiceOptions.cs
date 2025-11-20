using System;
using CommandLine;

namespace WuWaTPL.ProcessControllerService
{
	// Token: 0x02000004 RID: 4
	public class ServiceOptions
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000007 RID: 7 RVA: 0x000022BC File Offset: 0x000004BC
		// (set) Token: 0x06000008 RID: 8 RVA: 0x000022C4 File Offset: 0x000004C4
		[Option('p', "pid", Required = true, HelpText = "Game PID")]
		public int ProcessId { get; set; }

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000009 RID: 9 RVA: 0x000022CD File Offset: 0x000004CD
		// (set) Token: 0x0600000A RID: 10 RVA: 0x000022D5 File Offset: 0x000004D5
		[Option('i', "interval", Default = 5000, HelpText = "Process polling interval")]
		public int Interval { get; set; }

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000022DE File Offset: 0x000004DE
		// (set) Token: 0x0600000C RID: 12 RVA: 0x000022E6 File Offset: 0x000004E6
		[Option('d', "deferment", Default = 15000, HelpText = "Loop deferment interval")]
		public int Deferment { get; set; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000D RID: 13 RVA: 0x000022EF File Offset: 0x000004EF
		// (set) Token: 0x0600000E RID: 14 RVA: 0x000022F7 File Offset: 0x000004F7
		[Option('s', "post-start-path", HelpText = "The location of the binary file that will be launched after the target process terminates")]
		public string PostStartPath { get; set; }

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600000F RID: 15 RVA: 0x00002300 File Offset: 0x00000500
		// (set) Token: 0x06000010 RID: 16 RVA: 0x00002308 File Offset: 0x00000508
		[Option('a', "post-start-argument", HelpText = "An argument that will be passed to the target process after startup")]
		public string PostStartArgument { get; set; }
	}
}
