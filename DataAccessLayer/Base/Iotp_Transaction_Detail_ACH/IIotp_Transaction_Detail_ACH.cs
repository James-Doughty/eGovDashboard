using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DataAccessLayer
{
	public partial interface IIotp_Transaction_Detail_ACH
	{
		Task<IList<Model.Iotp_Transaction_Detail_ACH>> By_Account(
		string? account = null
		);
		Task<IList<Model.Iotp_Transaction_Detail_ACH>> By_Account_Type_Id(
		int? account_Type_Id = null
		);
		Task<IList<Model.Iotp_Transaction_Detail_ACH>> By_Iotp_Transaction_Id(
		int? iotp_Transaction_Id = null
		);
		Task<IList<Model.Iotp_Transaction_Detail_ACH>> By_Participant_Id(
		string? participant_Id = null
		);
		Task<IList<Model.Iotp_Transaction_Detail_ACH>> By_Routing(
		string? routing = null
		);
		Task<IList<Model.Iotp_Transaction_Detail_ACH>> By_Token(
		string? token = null
		);
		Task<Model.Iotp_Transaction_Detail_ACH> Save(
		Model.Iotp_Transaction_Detail_ACH __data,
		int? id = null
		);
	}
}
