// Version update - Build 1.24
using System;
using System.Threading;

namespace FlexiBarStub4.flexibar.pmscommadapter
{
    /// RD - 9/9/2022 -  

    /// <summary>
    /// Acts as a two-way bridge for Windows Service functionality.
    /// 
    /// </summary>

    public class ServiceWrapper : ExtendedWrapperListener
	 {

		private static ServiceWrapper ourInstance;

		private bool myIgnoreDeadlock = false;

		/// <summary>
		/// Default time that ThreadDumper sleeps between looking for the trigger file (s). TC </summary>
		private const int THREAD_DUMP_PERIOD = 10;

		/// <summary>
		/// Default time (in sec.) that DeadLockHandler sleeps between looking for dead locks </summary>
		private const int DEAD_LOCK_PERIOD = 30 * 60;

		/// <summary>
		/// Default name of the ThreadDumper trigger file. TC </summary>
		private const string THREAD_DUMP_FILE = "doThreadDump";

		public static ServiceWrapper get()
		{
			if (ourInstance == null)
			{
				ourInstance = new ServiceWrapper();
			}
			return ourInstance;
		}

		private ServiceWrapper()
		{
			// singleton
		}

		public override void controlEvent(int @event)
		{
			if (!WrapperManager.ControlledByNativeWrapper)
			{
				// We are not being controlled by the Wrapper, so
				// handle the event ourselves.
				if ((@event == WrapperManager.WRAPPER_CTRL_C_EVENT) || (@event == WrapperManager.WRAPPER_CTRL_CLOSE_EVENT) || (@event == WrapperManager.WRAPPER_CTRL_SHUTDOWN_EVENT))
				{
					WrapperManager.stop(0);
				}
			}
		}

		public override int? start(string[] args)
		{
			// Set up logging
	//		DOMConfigurator.configureAndWatch("config/serverlogging.xml");

			Thread t = new Thread(new Starter(this, args), "Flexibar Service runner");
			t.Start();

			return null;
		}


		public override int stop(int exitCode)
		{
			// Force logging into non-buffered mode. DOMConfigurator.configure disables reloading cfg from config
			// file
			WrapperManager.signalStopping(5000);

	//		DOMConfigurator.configure("config/serverlogging.xml");
	//		Enumeration<Appender> appenders = Logger.getRootLogger().getAllAppenders();
	//		Appender a;
	//		while (appenders.hasMoreElements()) {
	//			a = (appenders.nextElement());
	//			if (a instanceof FileAppender) {
	//				((FileAppender) a).setBufferedIO(false);
	//			}
	//		}

			// stop the server itself
			//PmsCommQueue.getInstance().shutdown(); 
			WrapperManager.signalStopped(exitCode);

			return exitCode;
		}

	//	void shutdown(Session session) {
			// if (WrapperManager.isControlledByNativeWrapper()) {
			// we need to exit quickly so operate in a different thread
	//		Thread t = new Thread(new Runnable() {
	//			@Override
	//			public void run() {
	//				Doze.doze(1000);
	//				WrapperManager.stop(0);
	//			}
	//		}, "MCS PMS Service stopper");
	//		t.start();
			// } else {
			// Hotel.shutdownX(false, session);
			// }
	//	}

		public override void filterMatched(string filter)
		{
			if (filter.Equals("FOUND A JAVA LEVEL DEADLOCK") && !myIgnoreDeadlock)
			{
				myIgnoreDeadlock = true;
				WrapperManager.restart();
			}
		}

		private class Starter : ThreadStart
		{
			private readonly ServiceWrapper outerInstance;

			internal string[] myArgs;

			internal Starter(ServiceWrapper outerInstance, string[] args)
			{
				this.outerInstance = outerInstance;
				myArgs = args;
			}

			public override void run()
			{
				// start a thread which will check for thread dump requests
				Thread t = new Thread(new ThreadDumper(outerInstance), "Thread dumper");
				t.Daemon = true;
				t.Start();
				Thread t2 = new Thread(new DeadLockHandler(outerInstance), "DeadLockHandler");
				t2.Daemon = true;
				t2.Start();
				//PmsCommQueue.start(myArgs); 			
			}
		}

		/// <summary>
		/// Will periodically check if thread dump has been requested
		/// </summary>
		private class ThreadDumper : ThreadStart
		{
			private readonly ServiceWrapper outerInstance;

			public ThreadDumper(ServiceWrapper outerInstance)
			{
				this.outerInstance = outerInstance;
			}

			public override void run()
			{
				File f = new File(THREAD_DUMP_FILE);
				int sleepTime = THREAD_DUMP_PERIOD * 1000;
				while (!Thread.interrupted())
				{
					try
					{
						Thread.Sleep(sleepTime);
					}
					catch (InterruptedException)
					{
						return;
					}
					if (f.exists())
					{
	//					ThreadMXBean threadMXBean = ManagementFactory.getThreadMXBean();
	//					for (ThreadInfo ti : threadMXBean.dumpAllThreads(true, true)) {
	//						System.out.println(ti);
	//					}
						WrapperManager.requestThreadDump();
						f.delete();
					}
				}
			}
		}

		/// <summary>
		/// Will periodically check dead locx
		/// </summary>
		private class DeadLockHandler : ThreadStart
		{
			private readonly ServiceWrapper outerInstance;

			public DeadLockHandler(ServiceWrapper outerInstance)
			{
				this.outerInstance = outerInstance;
			}


			public override void run()
			{
				int sleepTime = DEAD_LOCK_PERIOD * 1000;
				while (!outerInstance.myIgnoreDeadlock)
				{
					try
					{
						Thread.Sleep(sleepTime);
					}
					catch (InterruptedException)
					{
						return;
					}
					ThreadMXBean threadMXBean = ManagementFactory.ThreadMXBean;
					long[] deadlocks = threadMXBean.findDeadlockedThreads();
					if (deadlocks != null && deadlocks.Length > 0)
					{
						outerInstance.myIgnoreDeadlock = true;
						Console.WriteLine("DEADLOCK FOUND:");
						Console.WriteLine();
						foreach (ThreadInfo ti in threadMXBean.getThreadInfo(deadlocks, true, true))
						{
							Console.WriteLine(ti);
						}
						WrapperManager.restart();
					}
				}
			}
		}

		/// <summary>
		/// S3 server start entry point
		/// </summary>
		public static void Main(string[] args)
		{
			WrapperManager.start(get(), args);
		}

	 }
}