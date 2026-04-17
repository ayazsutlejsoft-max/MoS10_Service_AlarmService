using System.Collections.Generic;

/// 
namespace FlexiBarStub4.flexibar.pmscommadapter.pmsmonitor
{
    /// RD - 9/9/2022 -  
    /// <summary>    /// 
    /// </summary>


    public interface PmsCommListener<T> where T : PmsCommData
	{
		/// <param name="pmsCommDataCollection"> </param>
		void receiveData(ICollection<T> pmsCommDataCollection);
	}
}