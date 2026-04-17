namespace FlexiBarStub4.flexibar.pmscommadapter
{
    /// RD - 9/9/2022 -  
    /// <summary>
    /// Objects implementing this interface represent a single genuine VoidSale.
    /// </summary>
    public interface PmsVoidSale : PmsSale
	{
		/// <summary>
		/// Returns the time the VoidSale was logged
		/// </summary>
		/// <returns>   the time the VoidSale was logged. This will be sent in the form YYMMDDhhmm. </returns>
		DateTime VoidSaleTime {get;}

		/// <summary>
		/// Returns the VoidSale's unique ID. The genuine VoidSales are sent to the PMS according
		/// to the increasing order of these numbers.
		/// </summary>
		/// <returns>   the VoidSale number. </returns>
		int VoidSaleNumber {get;}
	}

}