/*-------------------------------------------------
* Copyright (c) Minibar North America. 2011
*-------------------------------------------------*/

namespace FlexiBarStub4.flexibar.pmscommadapter
{
    /// RD - 9/9/2022 -  
    /// <summary>
    /// Objects implementing this interface represent a single bar sale.
    /// </summary>
    public interface PmsSale
	{
		/// <returns>   the product description. The string will be filled or truncated to
		/// make it 20 characters long (left-justified, space filled). </returns>
		string Description {get;}


		/// <returns>   the item number (that is the index in the menu). The least significant two digits
		/// will be used (right-justified, zero filled). </returns>
		int ItemNumber {get;}


		/// <returns>   the price in the unit of local currency. The least significant 7
		/// digits will be used (right-justified, zero filled). </returns>
		int Price {get;}


		/// <returns>   the original (double) price (no zero filling, with decimal point) </returns>
		double ProductSalePrice {get;}


		/// <returns>   the room ID where the sale took place (not padded, not justified) </returns>
		string RoomID {get;}


		/// <returns>   the sale number. The least significant 5 digits will be used (right-justified,
		/// zero filled). </returns>
		int SaleNumber {get;}

		/// <summary>
		/// Returns the time the sale was logged
		/// </summary>
		/// <returns>   the time the sale was logged. This will be sent in the form YYMMDDhhmm. </returns>
		DateTime SaleTime {get;}
	}

}