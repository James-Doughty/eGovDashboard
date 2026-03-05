using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IIotp_Profile_Iotp_Transaction_Detail_Card
	{
		Task<IList<Model.Iotp_Profile_Iotp_Transaction_Detail_Card>> By_Iotp_Profile_Id(
		int? iotp_Profile_Id = null
		);
		Task<bool> Delete(
		int? iotp_Profile_Id = null,
		int? iotp_Transaction_Detail_Card_Id = null,
		int? user_Id_Stamp = null
		);
		Task<Model.Iotp_Profile_Iotp_Transaction_Detail_Card> Save(
		Model.Iotp_Profile_Iotp_Transaction_Detail_Card __data,
		int? iotp_Profile_Id = null
		);
	}
}
