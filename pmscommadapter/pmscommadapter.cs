using FlexiBarStub4.flexibar.mesgs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlexiBarStub4.pmscommadapter
{
    /// RD - 9/9/2022 -   
	/// <summary>s	
	/// </summary>
	/// <typeparam name="T"></typeparam>
    public interface Adapter<T> where T : Sendable
	{

		bool sendMessage(T msg);

		//MinibarConfig Config { get; set; }
		void stop();
		

		void openPort();
		void closePort();
		bool Offline { get; }

	}
}
